using UnityEngine;


namespace Blue42.Player
{
    public enum Handedness
    {
        Left,
        Right
    }

    public class PlayerHand : MonoBehaviour
    {
        [SerializeField] private Handedness handedness;
        [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor directInteractor;
        [SerializeField] private Transform catchAttachPoint;

        public Handedness Handedness => handedness;
        public UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor DirectInteractor => directInteractor;
        public Transform CatchAttachPoint => catchAttachPoint != null ? catchAttachPoint : transform;
        public bool IsBusy => directInteractor != null && directInteractor.hasSelection;

        private void Reset()
        {
            directInteractor = GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor>();
            catchAttachPoint = transform;
        }
    }
}
