using System.Collections;
using Blue42.Player;
using Blue42.XR;
using UnityEngine;

namespace Blue42.Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    public class Football : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody footballRigidbody;
        [SerializeField] private FootballGrabInteractable grabInteractable;
        [SerializeField] private Transform resetPoint;

        [Header("Tuning")]
        [SerializeField] private float catchLockoutSeconds = 0.15f;

        public PlayerHand CurrentHolder { get; private set; }
        public bool CanBeCaught { get; private set; } = true;
        public Rigidbody Rigidbody => footballRigidbody;

        private Coroutine catchLockoutRoutine;

        private void Reset()
        {
            footballRigidbody = GetComponent<Rigidbody>();
            grabInteractable = GetComponent<FootballGrabInteractable>();
        }

        private void Awake()
        {
            if (footballRigidbody == null)
            {
                footballRigidbody = GetComponent<Rigidbody>();
            }
        }

        public void SetHolder(PlayerHand hand)
        {
            CurrentHolder = hand;
            CanBeCaught = false;
        }

        public void OnReleased()
        {
            CurrentHolder = null;
            StartCatchLockout();
        }

        public void ResetBall()
        {
            if (resetPoint == null)
            {
                Debug.LogWarning("Football reset requested without a reset point assigned.", this);
                return;
            }

            if (grabInteractable != null && grabInteractable.isSelected)
            {
                grabInteractable.ForceRelease();
            }

            CurrentHolder = null;
            CanBeCaught = true;
            footballRigidbody.linearVelocity = Vector3.zero;
            footballRigidbody.angularVelocity = Vector3.zero;
            transform.SetPositionAndRotation(resetPoint.position, resetPoint.rotation);
        }

        private void StartCatchLockout()
        {
            if (catchLockoutRoutine != null)
            {
                StopCoroutine(catchLockoutRoutine);
            }

            catchLockoutRoutine = StartCoroutine(CatchLockoutRoutine());
        }

        private IEnumerator CatchLockoutRoutine()
        {
            CanBeCaught = false;
            yield return new WaitForSeconds(catchLockoutSeconds);
            CanBeCaught = true;
            catchLockoutRoutine = null;
        }
    }
}
