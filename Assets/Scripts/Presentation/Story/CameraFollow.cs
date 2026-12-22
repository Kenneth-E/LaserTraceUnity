using System.Collections;
using LaserTrace.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LaserTrace.Presentation
{
    /// <summary>Keeps the camera on the player, eased.</summary>
    public sealed class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float smoothTime = 0.15f;
        public float cameraZ = -10f;
        private Vector3 _velocity;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 goal = new Vector3(target.position.x, target.position.y, cameraZ);
            transform.position = Vector3.SmoothDamp(transform.position, goal, ref _velocity, smoothTime);
        }

        public void SnapToTarget()
        {
            if (target != null) transform.position = new Vector3(target.position.x, target.position.y, cameraZ);
            _velocity = Vector3.zero;
        }
    }
}
