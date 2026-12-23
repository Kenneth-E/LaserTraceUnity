using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The player: walks with WASD / arrow keys / gamepad stick, or toward wherever you click or tap. Clicking a panel walks over
    /// to it and opens it. E / Space / Enter / gamepad A uses the nearest panel.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class StoryPlayer : MonoBehaviour
    {
        public float speed = 4.5f;
        [Tooltip("Speed multiplier while sprinting (hold Shift, or the gamepad right trigger).")]
        public float sprintMultiplier = 1.65f;
        [Tooltip("Turned to face the direction of travel.")]
        [SerializeField] private Transform visual;

        private Rigidbody2D _body;
        private StoryWorld _world;
        private Vector2? _target;
        private StoryPanel _pendingPanel;
        private Vector2 _move;
        private Vector2 _lastPosition;
        private float _stuckTime;
        private float _sprint;          // 0..1, eased so sprinting ramps up and down instead of snapping
        private bool _sprintWanted;

        /// <summary>Tests can force sprinting on or off instead of reading the keyboard (null = read the real input).</summary>
        public bool? SprintOverride { get; set; }

        /// <summary>True while the player is moving faster than walking speed.</summary>
        public bool IsSprinting { get { return _sprint > 0.5f; } }


        /// <summary>When true the player ignores input and stands still (panel open, paused).</summary>
        public bool Frozen { get; set; }

        public Vector2 Position { get { return transform.position; } }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        public void Bind(StoryWorld world)
        {
            _world = world;
        }

        /// <summary>Puts the player somewhere instantly (spawn, continue, tests).</summary>
        public void Teleport(Vector2 position)
        {
            _target = null;
            _pendingPanel = null;
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            if (_body != null)
            {
                _body.position = position;
                _body.linearVelocity = Vector2.zero;
            }
        }

        private void Update()
        {
            _move = Vector2.zero;
            if (Frozen || _world == null)
            {
                _target = null;
                _pendingPanel = null;
                return;
            }

            Vector2 input = ReadDirection();
            if (input.sqrMagnitude > 0.01f)
            {
                _target = null;
                _pendingPanel = null;
                _move = Vector2.ClampMagnitude(input, 1f);
            }
            else
            {
                HandlePointer();
                if (_target.HasValue)
                {
                    Vector2 delta = _target.Value - Position;
                    if (_pendingPanel != null && _world.CanReach(_pendingPanel))
                    {
                        StoryPanel panel = _pendingPanel;
                        _target = null;
                        _pendingPanel = null;
                        _world.UsePanel(panel);
                    }
                    else if (delta.magnitude < 0.08f)
                    {
                        _target = null;
                    }
                    else
                    {
                        _move = delta.normalized;
                    }
                }
            }

            _sprintWanted = SprintOverride ?? ReadSprint();
            _sprint = Mathf.MoveTowards(_sprint, _sprintWanted && _move.sqrMagnitude > 0.01f ? 1f : 0f, Time.unscaledDeltaTime * 6f);

            if (InteractPressed()) _world.TryInteract();

            if (_move.sqrMagnitude > 0.01f && visual != null)
            {
                float angle = Mathf.Atan2(_move.y, _move.x) * Mathf.Rad2Deg - 90f;
                visual.rotation = Quaternion.Lerp(visual.rotation, Quaternion.Euler(0f, 0f, angle), 20f * Time.deltaTime);
            }
        }

        private void FixedUpdate()
        {
            _body.linearVelocity = _move * speed * Mathf.Lerp(1f, sprintMultiplier, _sprint);

            // Give up on click-to-move when walking into a wall.
            if (_target.HasValue)
            {
                float moved = (_body.position - _lastPosition).magnitude;
                _stuckTime = moved < speed * Time.fixedDeltaTime * 0.2f ? _stuckTime + Time.fixedDeltaTime : 0f;
                if (_stuckTime > 0.35f)
                {
                    _target = null;
                    _pendingPanel = null;
                    _stuckTime = 0f;
                }
            }
            _lastPosition = _body.position;
        }

        private static bool ReadSprint()
        {
            Keyboard k = Keyboard.current;
            if (k != null && (k.leftShiftKey.isPressed || k.rightShiftKey.isPressed)) return true;
            Gamepad g = Gamepad.current;
            return g != null && (g.rightTrigger.ReadValue() > 0.3f || g.leftStickButton.isPressed);
        }

        private static Vector2 ReadDirection()
        {
            Vector2 v = Vector2.zero;
            Keyboard k = Keyboard.current;
            if (k != null)
            {
                if (k.wKey.isPressed || k.upArrowKey.isPressed) v.y += 1f;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) v.y -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) v.x += 1f;
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) v.x -= 1f;
            }
            Gamepad g = Gamepad.current;
            if (g != null)
            {
                Vector2 stick = g.leftStick.ReadValue();
                if (stick.sqrMagnitude > 0.04f) v += stick;
                v += g.dpad.ReadValue();
            }
            return v;
        }

        private static bool InteractPressed()
        {
            Keyboard k = Keyboard.current;
            if (k != null && (k.eKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame)) return true;
            Gamepad g = Gamepad.current;
            return g != null && g.buttonSouth.wasPressedThisFrame;
        }

        private void HandlePointer()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
            Camera cam = Camera.main;
            if (cam == null) return;

            Vector3 screen = pointer.position.ReadValue();
            Vector2 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            WalkTo(world);
        }

        /// <summary>Click / tap handling: walk to a point, or to a panel and use it on arrival.</summary>
        public void WalkTo(Vector2 worldPoint)
        {
            StoryPanel panel = _world != null ? _world.PanelAt(worldPoint) : null;
            if (panel != null)
            {
                if (_world.CanReach(panel))
                {
                    _world.UsePanel(panel);
                    return;
                }
                _pendingPanel = panel;
                _target = panel.Position;
            }
            else
            {
                _pendingPanel = null;
                _target = worldPoint;
            }
            _stuckTime = 0f;
        }
    }
}
