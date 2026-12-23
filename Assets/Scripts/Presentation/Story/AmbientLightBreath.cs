using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>Slow "breathing" of a Light2D's intensity so wing lights feel alive. Skips lights that already flicker.</summary>
    [RequireComponent(typeof(Light2D))]
    public sealed class AmbientLightBreath : MonoBehaviour
    {
        public float amount = 0.07f;
        public float speed = 0.5f;
        private Light2D _light;
        private float _base, _phase;
        private bool _flickers;

        private void Awake()
        {
            _light = GetComponent<Light2D>();
            _flickers = GetComponent<FlickerLight>() != null;
            _base = _light.intensity;
            _phase = (transform.position.x * 1.7f + transform.position.y * 0.9f);
        }

        private void Update()
        {
            if (_flickers) return;
            _light.intensity = _base * (1f + amount * Mathf.Sin(Time.time * speed + _phase));
        }
    }
}
