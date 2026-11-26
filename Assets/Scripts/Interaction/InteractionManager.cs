using System.Collections.Generic;
using UnityEngine;
using ParadoxMarket.Core;

namespace ParadoxMarket.Interaction
{
    /// <summary>
    /// Detects the best nearby interactable object and dispatches [E] interactions.
    /// </summary>
    public class InteractionManager : MonoBehaviour
    {
        public static InteractionManager Instance { get; private set; }

        [SerializeField] private float defaultMaxDistance = 3.5f;

        private readonly List<InteractableObject> _sceneInteractables = new List<InteractableObject>();
        public InteractableObject CurrentTarget { get; private set; }

        private Transform _playerTransform;

        private void Awake()
        {
            Instance = this;
        }

        public void SetPlayer(Transform player)
        {
            _playerTransform = player;
        }

        public void RefreshInteractables()
        {
            _sceneInteractables.Clear();
            var found = FindObjectsByType<InteractableObject>(FindObjectsSortMode.None);
            _sceneInteractables.AddRange(found);
        }

        private void Start()
        {
            RefreshInteractables();
            if (_playerTransform == null)
            {
                var p = GameObject.FindWithTag("Player");
                if (p != null) _playerTransform = p.transform;
            }
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.CurrentPhase != GamePhase.Exploration)
            {
                CurrentTarget = null;
                return;
            }

            if (_playerTransform == null)
            {
                var p = GameObject.FindWithTag("Player");
                if (p != null) _playerTransform = p.transform;
                else return;
            }

            UpdateNearestTarget();

            if (CurrentTarget != null && InputHelper.WasInteractPressed())
            {
                CurrentTarget.Interact(_playerTransform.gameObject);
            }
        }

        private void UpdateNearestTarget()
        {
            InteractableObject best = null;
            float bestScore = float.MaxValue;
            Vector3 playerPos = _playerTransform.position;
            Transform camTf = UnityEngine.Camera.main != null ? UnityEngine.Camera.main.transform : _playerTransform;

            for (int i = 0; i < _sceneInteractables.Count; i++)
            {
                var item = _sceneInteractables[i];
                if (item == null || !item.gameObject.activeInHierarchy || !item.CanInteract) continue;

                float radius = item.InteractionRadius > 0f ? item.InteractionRadius : defaultMaxDistance;
                float dist = Vector3.Distance(playerPos, item.transform.position);
                if (dist > radius) continue;

                Vector3 toTarget = (item.transform.position - camTf.position).normalized;
                float anglePenalty = (1f - Vector3.Dot(camTf.forward, toTarget)) * 1.4f;
                float score = dist + anglePenalty;

                if (score < bestScore)
                {
                    bestScore = score;
                    best = item;
                }
            }

            CurrentTarget = best;
        }
    }
}
