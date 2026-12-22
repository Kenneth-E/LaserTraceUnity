using System.Collections;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>A failing fluorescent light: mostly steady, with occasional stutters. Pure atmosphere.</summary>
    [RequireComponent(typeof(Light2D))]
    public sealed class FlickerLight : MonoBehaviour
    {
        [Range(0f, 1f)] public float brokenness = 0.3f;
        private Light2D _light;
        private float _base;
        private float _next;

        private void Awake()
        {
            _light = GetComponent<Light2D>();
            _base = _light.intensity;
            _next = Time.time + Random.Range(1f, 4f);
        }

        private void Update()
        {
            if (Time.time < _next) return;
            StartCoroutine(Stutter());
            _next = Time.time + Random.Range(1.5f, 6f) / Mathf.Max(0.05f, brokenness);
        }

        private IEnumerator Stutter()
        {
            int blinks = Random.Range(1, 4);
            for (int i = 0; i < blinks; i++)
            {
                _light.intensity = _base * Random.Range(0f, 0.3f);
                yield return new WaitForSeconds(Random.Range(0.03f, 0.12f));
                _light.intensity = _base;
                yield return new WaitForSeconds(Random.Range(0.03f, 0.2f));
            }
        }
    }
}
