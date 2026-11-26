using System.Collections.Generic;
using UnityEngine;

namespace ParadoxMarket.Environment
{
    /// <summary>
    /// Visualizes The Formless One as a non-human void core with bent-light rings and orbiting shards.
    /// </summary>
    public class FormlessOneVisuals : MonoBehaviour
    {
        private Transform _voidCore;
        private readonly List<Transform> _distortionRings = new List<Transform>();
        private readonly List<Transform> _orbitingShards = new List<Transform>();
        private Light _auraLight;

        public void Configure(Transform voidCore, List<Transform> rings, List<Transform> shards, Light auraLight)
        {
            _voidCore = voidCore;
            _distortionRings.Clear();
            if (rings != null) _distortionRings.AddRange(rings);
            _orbitingShards.Clear();
            if (shards != null) _orbitingShards.AddRange(shards);
            _auraLight = auraLight;
        }

        private void Update()
        {
            float t = Time.time;

            if (_voidCore != null)
            {
                float breathe = 1f + Mathf.Sin(t * 1.4f) * 0.06f;
                _voidCore.localScale = Vector3.one * (3.2f * breathe);
            }

            for (int i = 0; i < _distortionRings.Count; i++)
            {
                var ring = _distortionRings[i];
                if (ring == null) continue;
                float dir = (i % 2 == 0) ? 1f : -1f;
                ring.Rotate(new Vector3(0.4f + i * 0.2f, 1f, 0.3f), dir * (16f + i * 9f) * Time.deltaTime, Space.Self);
            }

            for (int i = 0; i < _orbitingShards.Count; i++)
            {
                var shard = _orbitingShards[i];
                if (shard == null) continue;
                float angle = t * (0.45f + (i % 4) * 0.14f) + i * 0.9f;
                float radius = 3.6f + (i % 3) * 1.2f;
                float height = Mathf.Sin(t * 0.9f + i) * 1.4f;
                shard.localPosition = new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);
                shard.Rotate(Vector3.one, 45f * Time.deltaTime);
            }

            if (_auraLight != null)
            {
                _auraLight.intensity = 4.5f + Mathf.Sin(t * 1.8f) * 1.2f;
            }
        }
    }
}
