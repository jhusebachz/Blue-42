using Blue42.Gameplay;
using Blue42.Player;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Blue42.XR
{
    [RequireComponent(typeof(Rigidbody))]
    public class FootballGrabInteractable : UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable
    {
        [SerializeField] private Football football;
        [SerializeField] private float releaseVelocityScale = 1.15f;
        [SerializeField] private float releaseAngularVelocityScale = 1f;

        public Football Football => football;

        protected override void Awake()
        {
            base.Awake();

            if (football == null)
            {
                football = GetComponent<Football>();
            }

            movementType = MovementType.VelocityTracking;
            throwOnDetach = true;
            throwVelocityScale = releaseVelocityScale;
            throwAngularVelocityScale = releaseAngularVelocityScale;
        }

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);

            PlayerHand hand = args.interactorObject.transform.GetComponentInParent<PlayerHand>();
            football?.SetHolder(hand);
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            football?.OnReleased();
        }

        public void TryCatch(PlayerHand hand)
        {
            if (hand == null || hand.DirectInteractor == null || hand.IsBusy)
            {
                return;
            }

            hand.DirectInteractor.StartManualInteraction((UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable)this);
        }

        public void ForceRelease()
        {
            if (!isSelected || interactionManager == null || firstInteractorSelecting == null)
            {
                return;
            }

            interactionManager.SelectExit(firstInteractorSelecting, this);
        }
    }
}
