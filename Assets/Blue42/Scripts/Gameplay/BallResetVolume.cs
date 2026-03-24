using UnityEngine;

namespace Blue42.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class BallResetVolume : MonoBehaviour
    {
        private void Reset()
        {
            Collider triggerCollider = GetComponent<Collider>();
            triggerCollider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            Football football = other.GetComponentInParent<Football>();
            if (football != null)
            {
                football.ResetBall();
            }
        }
    }
}
