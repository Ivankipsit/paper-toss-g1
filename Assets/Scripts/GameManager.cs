using UnityEngine;
using UnityEngine.UI;

namespace PaperToss
{
    /// <summary>
    /// Tracks score, shows simple on-screen text, and resets the ball after a score or miss.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] float resetDelaySeconds = 1.1f;
        [SerializeField] float settleSpeedThreshold = 0.15f;
        [SerializeField] float settleGraceSeconds = 0.75f;

        Text scoreText;
        Text hintText;
        PaperBall paperBall;
        int score;
        bool roundResolved;
        float airborneTimer;
        float resetAt = -1f;

        void Awake()
        {
            Instance = this;
        }

        public void Bind(PaperBall ball, Text scoreLabel, Text hintLabel)
        {
            paperBall = ball;
            scoreText = scoreLabel;
            hintText = hintLabel;
            RefreshScoreUi();
            SetHint("Swipe / drag and release to throw");
        }

        public void NotifyThrown()
        {
            roundResolved = false;
            airborneTimer = 0f;
            resetAt = -1f;
            SetHint(string.Empty);
        }

        public void NotifyScored()
        {
            if (roundResolved)
            {
                return;
            }

            roundResolved = true;
            score += 1;
            RefreshScoreUi();
            SetHint("Nice shot!");
            ScheduleReset();
        }

        void Update()
        {
            if (paperBall == null || !paperBall.IsAirborne || roundResolved)
            {
                return;
            }

            airborneTimer += Time.deltaTime;
            if (airborneTimer < settleGraceSeconds)
            {
                return;
            }

            if (paperBall.IsSettled(settleSpeedThreshold))
            {
                roundResolved = true;
                SetHint("Miss — try again");
                ScheduleReset();
            }
        }

        void LateUpdate()
        {
            if (resetAt > 0f && Time.time >= resetAt)
            {
                resetAt = -1f;
                ResetRound();
            }
        }

        void ScheduleReset()
        {
            resetAt = Time.time + resetDelaySeconds;
        }

        void ResetRound()
        {
            if (paperBall == null)
            {
                return;
            }

            paperBall.ResetToThrowPoint();
            roundResolved = false;
            airborneTimer = 0f;
            SetHint("Swipe / drag and release to throw");
        }

        void RefreshScoreUi()
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score}";
            }
        }

        void SetHint(string message)
        {
            if (hintText != null)
            {
                hintText.text = message;
            }
        }
    }
}
