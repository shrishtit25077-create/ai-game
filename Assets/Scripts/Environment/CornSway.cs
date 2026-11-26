using UnityEngine;

namespace ParadoxMarket.Environment
{
    /// <summary>
    /// Simulates dry wind sweeping across Earth's cornfield stalks.
    /// </summary>
    public class CornSway : MonoBehaviour
    {
        [SerializeField] private float swaySpeed = 1.6f;
        [SerializeField] private float swayAngle = 7.5f;

        private float _phaseOffset;
        private Quaternion _baseRotation;

        private void Awake()
        {
            _baseRotation = transform.localRotation;
            _phaseOffset = (transform.position.x * 0.37f) + (transform.position.z * 0.23f);
        }

        private void Update()
        {
            float gust = Mathf.Sin(Time.time * swaySpeed + _phaseOffset)
                       + 0.4f * Mathf.Sin(Time.time * (swaySpeed * 2.1f) + _phaseOffset * 1.7f);
            float angleZ = gust * swayAngle * 0.5f;
            float angleX = gust * swayAngle * 0.25f;
            transform.localRotation = _baseRotation * Quaternion.Euler(angleX, 0f, angleZ);
        }
    }
}
