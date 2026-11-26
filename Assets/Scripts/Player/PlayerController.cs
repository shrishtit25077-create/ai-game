using UnityEngine;
using ParadoxMarket.Core;

namespace ParadoxMarket.Player
{
    /// <summary>
    /// Third-person character controller with walking, sprinting, gravity, and procedural limb animation.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 3.8f;
        [SerializeField] private float runSpeed = 6.6f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private float gravity = -18f;

        [Header("Procedural Rig (Optional)")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;

        private CharacterController _controller;
        private float _verticalVelocity;
        private float _stepTimer;
        private float _walkCycle;

        public bool IsMoving { get; private set; }
        public float CurrentSpeed { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (visualRoot == null && transform.childCount > 0)
            {
                visualRoot = transform.GetChild(0);
            }
        }

        public void BindLimbs(Transform root, Transform lLeg, Transform rLeg, Transform lArm, Transform rArm)
        {
            visualRoot = root;
            leftLeg = lLeg;
            rightLeg = rLeg;
            leftArm = lArm;
            rightArm = rArm;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentPhase != GamePhase.Exploration)
            {
                IsMoving = false;
                CurrentSpeed = 0f;
                ResetLimbPose();
                ApplyGravityOnly();
                return;
            }

            Vector2 moveInput = InputHelper.GetMoveAxis();
            bool hasMove = moveInput.sqrMagnitude > 0.01f;
            bool sprinting = hasMove && InputHelper.IsSprintHeld();
            float targetSpeed = hasMove ? (sprinting ? runSpeed : walkSpeed) : 0f;

            Vector3 moveDir = Vector3.zero;
            if (hasMove)
            {
                Transform camTf = UnityEngine.Camera.main != null ? UnityEngine.Camera.main.transform : transform;
                Vector3 camForward = Vector3.ProjectOnPlane(camTf.forward, Vector3.up).normalized;
                Vector3 camRight = Vector3.ProjectOnPlane(camTf.right, Vector3.up).normalized;
                if (camForward.sqrMagnitude < 0.001f) camForward = Vector3.forward;

                moveDir = (camForward * moveInput.y + camRight * moveInput.x).normalized;
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 motion = moveDir * targetSpeed + Vector3.up * _verticalVelocity;
            _controller.Move(motion * Time.deltaTime);

            CurrentSpeed = targetSpeed;
            IsMoving = hasMove;

            UpdateProceduralMotion(hasMove, sprinting);
        }

        private void ApplyGravityOnly()
        {
            if (_controller.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            _verticalVelocity += gravity * Time.deltaTime;
            _controller.Move(Vector3.up * (_verticalVelocity * Time.deltaTime));
        }

        private void UpdateProceduralMotion(bool moving, bool sprinting)
        {
            if (!moving)
            {
                ResetLimbPose();
                return;
            }

            float freq = sprinting ? 11f : 7.5f;
            float amp = sprinting ? 28f : 18f;
            _walkCycle += Time.deltaTime * freq;

            float swing = Mathf.Sin(_walkCycle) * amp;
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(-swing * 0.65f, 0f, 0f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(swing * 0.65f, 0f, 0f);

            _stepTimer -= Time.deltaTime;
            if (_stepTimer <= 0f)
            {
                _stepTimer = sprinting ? 0.34f : 0.50f;
                AudioManager.EnsureInstance().PlaySfx("footsteps_dirt", sprinting ? 0.42f : 0.28f, Random.Range(0.92f, 1.08f));
            }
        }

        private void ResetLimbPose()
        {
            float t = Time.deltaTime * 10f;
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Slerp(leftLeg.localRotation, Quaternion.identity, t);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Slerp(rightLeg.localRotation, Quaternion.identity, t);
            if (leftArm != null) leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, Quaternion.identity, t);
            if (rightArm != null) rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, Quaternion.identity, t);
        }
    }
}
