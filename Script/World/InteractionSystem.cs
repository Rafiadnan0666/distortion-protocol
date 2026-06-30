using UnityEngine;

namespace DistortionProtocol
{
    public class InteractionSystem : MonoBehaviour
    {
        [SerializeField] private float interactRadius = 2f;
        [SerializeField] private LayerMask interactLayers = ~0;
        private bool canAct = true;

        private void Awake()
        {
            EventBus.OnGameStateChanged += HandleStateChange;
        }

        private void OnDestroy()
        {
            EventBus.OnGameStateChanged -= HandleStateChange;
        }

        private void HandleStateChange(GameState state)
        {
            canAct = state == GameState.Exploration;
        }

        private void Update()
        {
            if (!canAct) return;
            if (!InputHandler.Instance.GetInteractInput()) return;

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRadius, interactLayers, -10f, 10f);
            GameObject nearest = null;
            float nearestDist = float.MaxValue;

            foreach (Collider2D hit in hits)
            {
                if (hit.gameObject == gameObject) continue;
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = hit.gameObject;
                }
            }

            if (nearest != null)
            {
                IInteractable interactable = nearest.GetComponent<IInteractable>();
                interactable?.Interact();
            }
        }
    }

    public interface IInteractable
    {
        void Interact();
    }
}
