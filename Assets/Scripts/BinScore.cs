using UnityEngine;

namespace PaperToss
{
    /// <summary>
    /// Trigger volume inside the bin. When the paper ball enters, tell GameManager to score.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class BinScore : MonoBehaviour
    {
        void Reset()
        {
            var col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PaperBall>() == null)
            {
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.NotifyScored();
            }
        }
    }
}
