using Blue42.Player;
using Blue42.XR;
using UnityEngine;

namespace Blue42.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class FootballCatchZone : MonoBehaviour
    {
        [SerializeField] private PlayerHand playerHand;
        [SerializeField] private float minimumCatchSpeed = 0.75f;

        private void Reset()
        {
            playerHand = GetComponentInParent<PlayerHand>();
            Collider triggerCollider = GetComponent<Collider>();
            triggerCollider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            FootballGrabInteractable grabInteractable = other.GetComponentInParent<FootballGrabInteractable>();
            if (grabInteractable == null)
            {
                return;
            }

            Football football = grabInteractable.Football;
            if (football == null || !football.CanBeCaught || playerHand == null || playerHand.IsBusy)
            {
                return;
            }

            if (football.Rigidbody.linearVelocity.magnitude < minimumCatchSpeed)
            {
                return;
            }

            grabInteractable.TryCatch(playerHand);
        }
    }
}
