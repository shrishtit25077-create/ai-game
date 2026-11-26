using UnityEngine;

namespace ParadoxMarket.Environment
{
    /// <summary>
    /// Slow surreal levitation and rotation for floating Paradox Market architecture and relics.
    /// </summary>
    public class ParadoxFloatingObject : MonoBehaviour
    {
        [SerializeField] private float floatAmplitude = 0.45f;
        [SerializeField] private float floatSpeed = 0.7f;
        [SerializeField] private Vector3 spinAxis = new Vector3(0f, 8f, 0f);

        private Vector3 _originPos;
        private float _phase;

        public void Configure(float amplitude, float speed, Vector3 spin)
        {
            floatAmplitude = amplitude;
            floatSpeed = speed;
            spinAxis = spin;
        }

        private void Start()
        {
            _originPos = transform.position;
            _phase = (transform.position.x + transform.position.z) * 0.31f;
        }

        private void Update()
        {
            float y = Mathf.Sin(Time.time * floatSpeed + _phase) * floatAmplitude;
            transform.position = _originPos + Vector3.up * y;
            transform.Rotate(spinAxis * Time.deltaTime, Space.Self);
        }
    }
}
