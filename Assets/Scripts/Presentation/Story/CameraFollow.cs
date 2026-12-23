using System.Collections;
using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>Keeps the camera on the player, eased. Can also "punch" in (a quick zoom with a tiny shake) to mark a big moment.</summary>
    public sealed class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float smoothTime = 0.15f;
        public float cameraZ = -10f;
        private Vector3 _velocity;
        private Vector3 _position;
        private bool _hasPosition;
        private Vector3 _shake;
        private float _baseSize;
        private Coroutine _punch;

        private void LateUpdate()
        {
            if (target == null) return;
            if (!_hasPosition)
            {
                _position = transform.position;
                _hasPosition = true;
            }
            Vector3 goal = new Vector3(target.position.x, target.position.y, cameraZ);
            _position = Vector3.SmoothDamp(_position, goal, ref _velocity, smoothTime);
            transform.position = _position + _shake;
        }

        public void SnapToTarget()
        {
            if (target != null) _position = new Vector3(target.position.x, target.position.y, cameraZ);
            _hasPosition = true;
            _velocity = Vector3.zero;
            transform.position = _position + _shake;
        }

        /// <summary>A brief zoom-in and shake. Skipped when reduced effects are on.</summary>
        public void Punch(float strength)
        {
            if (FeelSettings.ReducedEffects) return;
            var cam = GetComponent<Camera>();
            if (cam == null || !cam.orthographic) return;
            if (_punch != null)
            {
                StopCoroutine(_punch);
                cam.orthographicSize = _baseSize;
            }
            _punch = StartCoroutine(PunchRoutine(cam, strength));
        }

        private IEnumerator PunchRoutine(Camera cam, float strength)
        {
            _baseSize = cam.orthographicSize;
            const float seconds = 0.45f;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float k = 1f - t / seconds;
                float zoom = k * k * (3f - 2f * k); // smoothstep ease-out
                cam.orthographicSize = _baseSize - strength * 2.2f * zoom;
                Vector2 jitter = Random.insideUnitCircle * strength * 0.22f * k * k;
                _shake = new Vector3(jitter.x, jitter.y, 0f);
                yield return null;
            }
            cam.orthographicSize = _baseSize;
            _shake = Vector3.zero;
            _punch = null;
        }

        private void OnDisable()
        {
            _shake = Vector3.zero;
            if (_punch != null)
            {
                var cam = GetComponent<Camera>();
                if (cam != null) cam.orthographicSize = _baseSize;
                _punch = null;
            }
        }
    }
}
