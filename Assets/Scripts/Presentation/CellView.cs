using System.Collections;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    public enum CellMark
    {
        None,
        /// <summary>An exit of the puzzle (shown after answering).</summary>
        Exit,
        /// <summary>A cell the player picked that is not an exit.</summary>
        Wrong
    }

    /// <summary>One square of the board: background, optional object sprite, and a highlight frame. Created by <see cref="BoardView"/>.</summary>
    public sealed class CellView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private BoardView _owner;
        private Image _background;
        private Image _object;
        private Image _frame;
        private Image _badge;
        private Text _label;
        private bool _selectable;
        private bool _target;
        private Color _targetColor = Theme.Orange;
        private bool _selected;
        private bool _hint;
        private bool _hover;
        private CellMark _mark;
        private bool _activated;
        private int _teleporterIndex;
        private float _angle;
        private float _angleTarget;
        private bool _rotating;
        private Coroutine _pulse;

        public Pos Position { get; private set; }
        public CellType Type { get; private set; }
        public bool IsRotatable { get { return Type.IsRotatable(); } }
        public float ObjectAngle { get { return _angleTarget; } }
        public bool IsActivated { get { return _activated; } }

        public static CellView Create(BoardView owner, RectTransform parent, Pos position, Cell cell, PuzzleGrid grid, float size)
        {
            RectTransform root = UiFactory.Create("Cell_" + position.Row + "_" + position.Col, parent);
            UiFactory.Place(root, new Vector2(0f, 1f),
                new Vector2((position.Col + 0.5f) * size, -(position.Row + 0.5f) * size), new Vector2(size - 4f, size - 4f));

            var view = root.gameObject.AddComponent<CellView>();
            view.Build(owner, position, cell, grid, size);
            return view;
        }

        private void Build(BoardView owner, Pos position, Cell cell, PuzzleGrid grid, float size)
        {
            _owner = owner;
            Position = position;
            Type = cell.Type;
            _teleporterIndex = cell.TeleporterIndex;

            if (cell.Type == CellType.Void)
            {
                _selectable = false;
                _background = UiFactory.AddImage((RectTransform)transform, Color.clear, null, false);
                _background.enabled = false;

                RectTransform voidObjectRect = UiFactory.Create("Object", transform);
                _object = UiFactory.AddImage(voidObjectRect, Color.clear);
                _object.enabled = false;

                RectTransform voidFrameRect = UiFactory.Stretch(UiFactory.Create("Frame", transform), 0f);
                _frame = UiFactory.AddImage(voidFrameRect, Color.clear, ProceduralSprites.Frame);
                _frame.enabled = false;

                RectTransform voidBadgeRect = UiFactory.Create("Badge", transform);
                _badge = UiFactory.AddImage(voidBadgeRect, Color.clear, ProceduralSprites.Rotator);
                _badge.enabled = false;
                return;
            }

            bool isEdge = grid.IsEdge(position);
            bool isCorner = grid.IsCorner(position);
            bool isEntry = position == grid.Entry;
            // Corners can be tapped, like the original (they are simply never right).
            _selectable = isEdge && !isEntry;

            // Floor: the original floor tiles when available (corners were never drawn, so they stay dark), else flat colours.
            Sprite floor = isCorner ? null : ObjectVisuals.FloorSprite(isEdge);
            Color background;
            if (floor != null) background = Color.white;
            else if (isCorner) background = Theme.CellCorner;
            else if (isEntry && !ObjectVisuals.UseTileArt) background = Theme.CellEntry;
            else background = isEdge ? Theme.CellEdge : Theme.Cell;
            _background = UiFactory.AddImage((RectTransform)transform, background, floor, true);

            RectTransform objectRect = UiFactory.Create("Object", transform);
            float objectSize = (size - 4f) * ObjectVisuals.ObjectScale;
            UiFactory.Place(objectRect, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(objectSize, objectSize));
            _object = UiFactory.AddImage(objectRect, Color.white);
            _object.enabled = false;

            RectTransform frameRect = UiFactory.Stretch(UiFactory.Create("Frame", transform), 0f);
            _frame = UiFactory.AddImage(frameRect, Color.clear, ProceduralSprites.Frame);
            _frame.enabled = false;

            // Small "rotate me" mark in the corner for pieces the player can turn (Route it). Hidden by default.
            float badge = Mathf.Max(14f, size * 0.26f);
            RectTransform badgeRect = UiFactory.Place(UiFactory.Create("Badge", transform), new Vector2(1f, 1f),
                new Vector2(-badge * 0.55f, -badge * 0.55f), new Vector2(badge, badge));
            _badge = UiFactory.AddImage(badgeRect, new Color(1f, 1f, 1f, 0.9f), ProceduralSprites.Rotator);
            _badge.enabled = false;

            if (isEntry)
            {
                _object.enabled = true;
                _object.sprite = ObjectVisuals.EntrySprite();
                _object.color = ObjectVisuals.EntryTint();
                _angle = _angleTarget = -90f * ObjectVisuals.EntryTurns(grid.EntryDirection);
            }
            else if (ObjectVisuals.IsDrawn(cell.Type))
            {
                _object.enabled = true;
                _object.sprite = ObjectVisuals.SpriteFor(cell.Type, cell.TeleporterIndex, false);
                _object.color = ObjectVisuals.TintFor(cell.Type, cell.TeleporterIndex);
                _angle = _angleTarget = -90f * ObjectVisuals.QuarterTurns(cell.Type, cell.Orientation);
            }
            _object.rectTransform.localEulerAngles = new Vector3(0f, 0f, _angle);
        }

        // ------------------------------------------------------------------ state

        /// <summary>
        /// Redraws the object on this cell (Deduce it: a covered cell showing the player's current guess).
        /// The cell's frame, badge and marks are left alone.
        /// </summary>
        public void ShowObject(Cell cell)
        {
            Type = cell.Type;
            _teleporterIndex = cell.TeleporterIndex;
            _activated = false;
            if (!ObjectVisuals.IsDrawn(cell.Type))
            {
                _object.enabled = false;
                return;
            }
            _object.enabled = true;
            _object.sprite = ObjectVisuals.SpriteFor(cell.Type, cell.TeleporterIndex, false);
            _object.color = ObjectVisuals.TintFor(cell.Type, cell.TeleporterIndex);
            _angle = _angleTarget = -90f * ObjectVisuals.QuarterTurns(cell.Type, cell.Orientation);
            _object.rectTransform.localEulerAngles = new Vector3(0f, 0f, _angle);
        }

        /// <summary>A small note in the corner of the cell (Deduce it: the test log on the edge cells). Rich text is allowed; empty clears it.</summary>
        public void SetLabel(string text)
        {
            if (_label == null)
            {
                if (string.IsNullOrEmpty(text)) return;
                RectTransform rt = UiFactory.Create("Label", transform);
                UiFactory.Stretch(rt, 2f);
                _label = rt.gameObject.AddComponent<Text>();
                _label.font = UiFactory.FallbackFont();
                _label.fontStyle = FontStyle.Bold;
                _label.alignment = TextAnchor.LowerCenter;
                _label.horizontalOverflow = HorizontalWrapMode.Overflow;
                _label.verticalOverflow = VerticalWrapMode.Overflow;
                _label.supportRichText = true;
                _label.raycastTarget = false;
                _label.resizeTextForBestFit = true;
                _label.resizeTextMinSize = 10;
                _label.resizeTextMaxSize = Mathf.Max(14, Mathf.RoundToInt(((RectTransform)transform).sizeDelta.x * 0.3f));
            }
            _label.text = text ?? "";
        }

        public string Label { get { return _label != null ? _label.text : ""; } }

        public void SetSelected(bool selected)
        {
            bool changed = selected != _selected;
            _selected = selected;
            RefreshFrame();
            if (!changed || !isActiveAndEnabled) return;

            // Crisp feedback on the player's own choice: a tick, and a small pop of the frame (no pop with reduced effects).
            SoundPlayer.PlayTick(selected);
            if (selected && !FeelSettings.ReducedEffects)
            {
                if (_pop != null) StopCoroutine(_pop);
                _pop = StartCoroutine(PopRoutine());
            }
        }

        private Coroutine _pop;

        private IEnumerator PopRoutine()
        {
            RectTransform rt = _frame.rectTransform;
            const float seconds = 0.14f;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float f = t / seconds;
                rt.localScale = Vector3.one * Mathf.Lerp(1.28f, 1f, 1f - (1f - f) * (1f - f));
                yield return null;
            }
            rt.localScale = Vector3.one;
            _pop = null;
        }

        /// <summary>Grows the cell in from nothing after <paramref name="delay"/> seconds (the panel-open ripple).</summary>
        public void PlayIntro(float delay)
        {
            if (!isActiveAndEnabled) return;
            transform.localScale = Vector3.zero;
            StartCoroutine(IntroRoutine(delay));
        }

        private IEnumerator IntroRoutine(float delay)
        {
            for (float t = 0f; t < delay; t += Time.unscaledDeltaTime) yield return null;
            const float seconds = 0.22f;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float f = t / seconds;
                // ease-out-back: overshoots slightly, then settles
                float s = 1f + 2.2f * Mathf.Pow(f - 1f, 3f) + 1.2f * Mathf.Pow(f - 1f, 2f);
                transform.localScale = Vector3.one * Mathf.Max(0f, s);
                yield return null;
            }
            transform.localScale = Vector3.one;
        }

        public void SetHint(bool hint)
        {
            _hint = hint;
            RefreshFrame();
        }

        public void SetMark(CellMark mark)
        {
            _mark = mark;
            RefreshFrame();
        }

        /// <summary>Marks a cell the laser must reach (Route/Branch): a pulsing target frame.</summary>
        public void SetTarget(bool target, Color? color = null)
        {
            _target = target;
            _targetColor = color ?? Theme.Orange;
            RefreshFrame();
        }

        /// <summary>Shows the small rotate badge on pieces the player can tap.</summary>
        public void SetTappable(bool tappable)
        {
            if (Type == CellType.Void)
            {
                _badge.enabled = false;
                return;
            }
            _badge.enabled = tappable;
        }

        public bool IsTarget { get { return _target; } }
        public Color TargetColor { get { return _targetColor; } }
        public bool HasBadge { get { return _badge.enabled; } }

        public void SetActivated(bool activated)
        {
            if (Type != CellType.ActivatedBumper || _activated == activated) return;
            _activated = activated;
            _object.sprite = ObjectVisuals.SpriteFor(Type, _teleporterIndex, activated);
        }

        /// <summary>Pulses the hint/target frame (called every frame by the board).</summary>
        public void SetHintPulse(float alpha)
        {
            if (_hint && _mark == CellMark.None && !_selected) _frame.color = new Color(Theme.Cyan.r, Theme.Cyan.g, Theme.Cyan.b, alpha);
            else if (_target && _mark == CellMark.None && !_selected) _frame.color = new Color(_targetColor.r, _targetColor.g, _targetColor.b, alpha);
        }

        private void RefreshFrame()
        {
            if (Type == CellType.Void)
            {
                _frame.enabled = false;
                return;
            }

            Color color;
            if (_mark == CellMark.Exit) color = Theme.Green;
            else if (_mark == CellMark.Wrong) color = Theme.Red;
            else if (_selected) color = Theme.Yellow;
            else if (_hint) color = Theme.Cyan;
            else if (_target) color = _targetColor;
            else if (_hover && _owner != null && _owner.IsClickable(this)) color = new Color(1f, 1f, 1f, 0.35f);
            else
            {
                _frame.enabled = false;
                return;
            }
            _frame.enabled = true;
            _frame.color = color;
        }

        // ------------------------------------------------------------------ animation

        public void Pulse()
        {
            if (!_object.enabled || !isActiveAndEnabled) return;
            if (_pulse != null) StopCoroutine(_pulse);
            _pulse = StartCoroutine(PulseRoutine());
        }

        private IEnumerator PulseRoutine()
        {
            RectTransform rt = _object.rectTransform;
            const float up = 0.07f, down = 0.14f;
            for (float t = 0f; t < up; t += Time.deltaTime)
            {
                rt.localScale = Vector3.one * Mathf.Lerp(1f, 1.3f, t / up);
                yield return null;
            }
            for (float t = 0f; t < down; t += Time.deltaTime)
            {
                rt.localScale = Vector3.one * Mathf.Lerp(1.3f, 1f, t / down);
                yield return null;
            }
            rt.localScale = Vector3.one;
            _pulse = null;
        }

        /// <summary>Spins the object 90 degrees clockwise (rotator button effect).</summary>
        public void RotateClockwise()
        {
            if (!_object.enabled) return;
            _angleTarget -= 90f;
            if (!_rotating && isActiveAndEnabled) StartCoroutine(RotateRoutine());
            else if (!isActiveAndEnabled) _object.rectTransform.localEulerAngles = new Vector3(0f, 0f, _angleTarget);
        }

        /// <summary>Spins the object 90 degrees counter-clockwise (counter-rotator button effect).</summary>
        public void RotateCounterClockwise()
        {
            if (!_object.enabled) return;
            _angleTarget += 90f;
            if (!_rotating && isActiveAndEnabled) StartCoroutine(RotateRoutine());
            else if (!isActiveAndEnabled) _object.rectTransform.localEulerAngles = new Vector3(0f, 0f, _angleTarget);
        }

        private IEnumerator RotateRoutine()
        {
            _rotating = true;
            while (!Mathf.Approximately(_angle, _angleTarget))
            {
                _angle = Mathf.MoveTowards(_angle, _angleTarget, 720f * Time.deltaTime);
                _object.rectTransform.localEulerAngles = new Vector3(0f, 0f, _angle);
                yield return null;
            }
            _rotating = false;
        }

        // ------------------------------------------------------------------ pointer events

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_owner != null) _owner.NotifyCellClicked(this);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hover = true;
            RefreshFrame();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hover = false;
            RefreshFrame();
        }

        /// <summary>True for edge cells the player may pick as an answer (not the entry).</summary>
        public bool IsSelectable { get { return _selectable; } }

        /// <summary>Re-evaluates the hover highlight (after the board's clickable rules change).</summary>
        public void RefreshHighlight()
        {
            RefreshFrame();
        }
    }
}
