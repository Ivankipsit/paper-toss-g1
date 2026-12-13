using UnityEngine;

namespace PaperToss
{
    /// <summary>
    /// Mouse / touch swipe → impulse on the paper ball.
    /// Drag on screen, release to throw. Works in Editor (mouse) and on phones (touch).
    /// </summary>
    public class ThrowController : MonoBehaviour
    {
        [SerializeField] float powerScale = 0.045f;
        [SerializeField] float maxImpulse = 12f;
        [SerializeField] float upwardBias = 4.5f;
        [SerializeField] float forwardBias = 6.5f;
        [SerializeField] float minSwipePixels = 40f;
        [SerializeField] float torqueScale = 0.02f;

        PaperBall paperBall;
        bool dragging;
        Vector2 pressScreenPos;
        float pressTime;

        public void Bind(PaperBall ball, Camera cam)
        {
            paperBall = ball;
            // Camera reserved for a later aim-assist pass; screen-space swipe is enough for v0.
            _ = cam;
        }

        void Update()
        {
            if (paperBall == null || paperBall.IsAirborne)
            {
                return;
            }

            if (TryGetPointerDown(out Vector2 downPos))
            {
                dragging = true;
                pressScreenPos = downPos;
                pressTime = Time.unscaledTime;
            }

            if (!dragging)
            {
                return;
            }

            if (TryGetPointerUp(out Vector2 upPos))
            {
                dragging = false;
                TryThrow(pressScreenPos, upPos, Time.unscaledTime - pressTime);
            }
        }

        void TryThrow(Vector2 from, Vector2 to, float durationSeconds)
        {
            Vector2 delta = to - from;
            if (delta.magnitude < minSwipePixels)
            {
                return;
            }

            // Screen Y = "up the desk toward the bin"; screen X = left/right aim.
            float clampedDuration = Mathf.Max(0.05f, durationSeconds);
            Vector3 impulse = new Vector3(
                delta.x * powerScale,
                Mathf.Abs(delta.y) * powerScale * 0.35f + upwardBias,
                Mathf.Max(0f, delta.y) * powerScale + forwardBias);

            // Faster flicks hit harder.
            impulse *= Mathf.Clamp(0.35f / clampedDuration, 0.75f, 2.2f);
            if (impulse.magnitude > maxImpulse)
            {
                impulse = impulse.normalized * maxImpulse;
            }

            Vector3 torque = new Vector3(
                -delta.y * torqueScale,
                delta.x * torqueScale,
                0f);

            paperBall.ApplyThrowImpulse(impulse, torque);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.NotifyThrown();
            }
        }

        static bool TryGetPointerDown(out Vector2 position)
        {
            if (Input.GetMouseButtonDown(0))
            {
                position = Input.mousePosition;
                return true;
            }

            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                position = Input.GetTouch(0).position;
                return true;
            }

            position = default;
            return false;
        }

        static bool TryGetPointerUp(out Vector2 position)
        {
            if (Input.GetMouseButtonUp(0))
            {
                position = Input.mousePosition;
                return true;
            }

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    position = touch.position;
                    return true;
                }
            }

            position = default;
            return false;
        }
    }
}
