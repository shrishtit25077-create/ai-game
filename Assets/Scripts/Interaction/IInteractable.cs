using UnityEngine;

namespace ParadoxMarket.Interaction
{
    public interface IInteractable
    {
        string PromptText { get; }
        bool CanInteract { get; }
        Vector3 MarkerPosition { get; }
        void Interact(GameObject interactor);
    }
}
