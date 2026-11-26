using UnityEngine;

namespace ParadoxMarket.Environment
{
    /// <summary>
    /// Controls wind-blown dust particle system and subtle directional light haze.
    /// </summary>
    public class DustStormController : MonoBehaviour
    {
        private Transform _followTarget;
        private ParticleSystem _dustSystem;

        public void Initialize(Transform followTarget, Color dustColor, float emissionRate = 90f)
        {
            _followTarget = followTarget;

            _dustSystem = gameObject.AddComponent<ParticleSystem>();
            var main = _dustSystem.main;
            main.loop = true;
            main.startLifetime = 4.5f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 7.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.32f);
            main.startColor = dustColor;
            main.maxParticles = 600;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = _dustSystem.emission;
            emission.rateOverTime = emissionRate;

            var shape = _dustSystem.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(36f, 6f, 36f);

            var vel = _dustSystem.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(2.2f);
            vel.y = new ParticleSystem.MinMaxCurve(-0.15f);
            vel.z = new ParticleSystem.MinMaxCurve(1.1f);

            var renderer = GetComponent<ParticleSystemRenderer>();
            var mat = new Material(Shader.Find("Particles/Standard Unlit"));
            mat.color = dustColor;
            renderer.material = mat;
        }

        private void LateUpdate()
        {
            if (_followTarget != null)
            {
                transform.position = _followTarget.position + new Vector3(-8f, 2.5f, -6f);
            }
        }
    }
}
