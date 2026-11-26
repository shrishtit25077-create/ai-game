using UnityEngine;
using ParadoxMarket.Core;

namespace ParadoxMarket.CameraSystem
{
    /// <summary>
    /// Smooth third-person orbit camera with collision avoidance, cinematic shot transitions, and shake.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public static CameraController Instance { get; private set; }

        [Header("Follow Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.55f, 0f);
        [SerializeField] private float distance = 4.2f;
        [SerializeField] private float minPitch = -22f;
        [SerializeField] private float maxPitch = 58f;
        [SerializeField] private float followSmooth = 12f;
        [SerializeField] private LayerMask collisionMask = ~0;

        private float _yaw;
        private float _pitch = 14f;

        private bool _cinematicOverride;
        private Vector3 _cinematicPosition;
        private Quaternion _cinematicRotation;
        private float _cinematicBlendSpeed = 3.5f;
        private Transform _cinematicLookTarget;

        private float _shakeTimer;
        private float _shakeDuration;
        private float _shakeIntensity;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (target == null)
            {
                var player = GameObject.FindWithTag("Player");
                if (player != null) target = player.transform;
            }
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
            }
        }

        public void SetTarget(Transform newTarget, float defaultDistance = 4.2f)
        {
            target = newTarget;
            distance = defaultDistance;
            if (target != null) _yaw = target.eulerAngles.y;
        }

        public void SetCinematicShot(Vector3 worldPos, Quaternion worldRot, float blendSpeed = 3.5f)
        {
            _cinematicOverride = true;
            _cinematicLookTarget = null;
            _cinematicPosition = worldPos;
            _cinematicRotation = worldRot;
            _cinematicBlendSpeed = blendSpeed;
        }

        public void SetCinematicFocus(Vector3 worldPos, Transform lookAtTarget, float blendSpeed = 3.5f)
        {
            _cinematicOverride = true;
            _cinematicPosition = worldPos;
            _cinematicLookTarget = lookAtTarget;
            _cinematicBlendSpeed = blendSpeed;
        }

        public void ClearCinematicShot()
        {
            _cinematicOverride = false;
            _cinematicLookTarget = null;
        }

        public void TriggerShake(float intensity, float duration)
        {
            _shakeIntensity = intensity;
            _shakeDuration = Mathf.Max(0.05f, duration);
            _shakeTimer = _shakeDuration;
        }

        private void LateUpdate()
        {
            Vector3 desiredPos;
            Quaternion desiredRot;

            if (_cinematicOverride)
            {
                desiredPos = _cinematicPosition;
                desiredRot = _cinematicLookTarget != null
                    ? Quaternion.LookRotation((_cinematicLookTarget.position - _cinematicPosition).normalized, Vector3.up)
                    : _cinematicRotation;

                transform.position = Vector3.Lerp(transform.position, desiredPos, Time.unscaledDeltaTime * _cinematicBlendSpeed);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.unscaledDeltaTime * _cinematicBlendSpeed);
            }
            else if (target != null)
            {
                if (GameManager.Instance == null || GameManager.Instance.CurrentPhase == GamePhase.Exploration)
                {
                    float sens = GameManager.Instance != null ? GameManager.Instance.Settings.mouseSensitivity : 2f;
                    Vector2 look = InputHelper.GetLookDelta();
                    _yaw += look.x * sens;
                    _pitch = Mathf.Clamp(_pitch - look.y * sens, minPitch, maxPitch);
                }

                Quaternion orbitRot = Quaternion.Euler(_pitch, _yaw, 0f);
                Vector3 pivot = target.position + pivotOffset;
                Vector3 offsetDir = orbitRot * Vector3.back;

                float adjustedDist = distance;
                if (Physics.SphereCast(pivot, 0.22f, offsetDir, out RaycastHit hit, distance, collisionMask, QueryTriggerInteraction.Ignore))
                {
                    if (!hit.collider.CompareTag("Player"))
                    {
                        adjustedDist = Mathf.Clamp(hit.distance - 0.15f, 0.7f, distance);
                    }
                }

                desiredPos = pivot + offsetDir * adjustedDist;
                desiredRot = Quaternion.LookRotation((pivot - desiredPos).normalized, Vector3.up);

                transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * followSmooth);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * followSmooth);
            }

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                float strength = _shakeIntensity * Mathf.Clamp01(_shakeTimer / _shakeDuration);
                transform.position += Random.insideUnitSphere * strength;
            }
        }
    }
}
