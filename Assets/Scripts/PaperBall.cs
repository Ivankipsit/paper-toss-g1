using UnityEngine;

namespace PaperToss
{
    /// <summary>
    /// Thin wrapper around the ball Rigidbody: throw state, settle checks, and reset pose.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PaperBall : MonoBehaviour
    {
        Rigidbody body;
        Vector3 startPosition;
        Quaternion startRotation;

        public bool IsAirborne { get; private set; }

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            startPosition = transform.position;
            startRotation = transform.rotation;
            CaptureStartPose();
            PrepareForThrow();
        }

        public void CaptureStartPose()
        {
            startPosition = transform.position;
            startRotation = transform.rotation;
        }

        public void PrepareForThrow()
        {
            IsAirborne = false;
            body.isKinematic = true;
            body.useGravity = false;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            transform.SetPositionAndRotation(startPosition, startRotation);
        }

        public void ApplyThrowImpulse(Vector3 impulse, Vector3 torque)
        {
            body.isKinematic = false;
            body.useGravity = true;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.AddForce(impulse, ForceMode.Impulse);
            body.AddTorque(torque, ForceMode.Impulse);
            IsAirborne = true;
        }

        public bool IsSettled(float speedThreshold)
        {
            if (!IsAirborne || body.isKinematic)
            {
                return false;
            }

            return body.linearVelocity.sqrMagnitude <= speedThreshold * speedThreshold
                   && body.angularVelocity.sqrMagnitude <= speedThreshold * speedThreshold;
        }

        public void ResetToThrowPoint()
        {
            PrepareForThrow();
        }
    }
}
