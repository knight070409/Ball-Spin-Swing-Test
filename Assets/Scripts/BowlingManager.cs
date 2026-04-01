using UnityEngine;

/// <summary>
/// Master controller for the bowling game flow.
/// Flow: Select Side ? Select Mode (Spin/Swing) ? Use Meter ? Bowl
/// </summary>
public class BowlingManager : MonoBehaviour
{
    public static BowlingManager Instance { get; private set; }

    public enum BowlingState
    {
        SelectingSide,
        SelectingMode,
        UsingMeter,
        ReadyToBowl,
        Bowling,
        BallComplete
    }

    public enum BowlingMode { None, Spin, Swing }
    public enum BowlingSide { Left, Right }

    [Header(" Current State ")]
    [SerializeField] private BowlingState currentState = BowlingState.SelectingSide;
    [SerializeField] private BowlingMode currentMode = BowlingMode.None;
    [SerializeField] private BowlingSide currentSide = BowlingSide.Right;

    [Header("Meter Result (0–1)")]
    [SerializeField, Range(0f, 1f)] private float meterStrength = 0f;

    [Header(" References ")]
    [SerializeField] private BowlingMeter bowlingMeter;
    [SerializeField] private BallLauncher ballLauncher;
    [SerializeField] private UIController uiController;
    [SerializeField] private BounceMarker bounceMarker;

    public BowlingState CurrentState => currentState;
    public BowlingMode CurrentMode => currentMode;
    public BowlingSide CurrentSide => currentSide;
    public float MeterStrength => meterStrength;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        EnterState(BowlingState.SelectingSide);
    }

    /// <summary>Called by Left / Right direction buttons.</summary>

    public void OnSideSelected(bool isLeft)
    {
        if (currentState != BowlingState.SelectingSide) return;

        currentSide = isLeft ? BowlingSide.Left : BowlingSide.Right;

        bounceMarker?.HideMarker(); // LOCK marker

        EnterState(BowlingState.SelectingMode);
    }

    /// <summary>Called by Spin button.</summary>
    public void OnSpinSelected()
    {
        if (currentState != BowlingState.SelectingMode) return;

        currentMode = BowlingMode.Spin;
        Debug.Log("[BowlingManager] Mode: Spin");
        EnterState(BowlingState.UsingMeter);
    }

    /// <summary>Called by Swing button.</summary>
    public void OnSwingSelected()
    {
        if (currentState != BowlingState.SelectingMode) return;

        currentMode = BowlingMode.Swing;
        Debug.Log("[BowlingManager] Mode: Swing");
        EnterState(BowlingState.UsingMeter);
    }

    /// <summary>Called by BowlingMeter when the player stops it.</summary>
    public void OnMeterStopped(float strength)
    {
        if (currentState != BowlingState.UsingMeter) return;

        meterStrength = strength;
        Debug.Log($"[BowlingManager] Meter stopped. Strength: {strength:P0}");
        EnterState(BowlingState.ReadyToBowl);
    }

    /// <summary>Called by Bowl button.</summary>
    public void OnBowlButtonPressed()
    {
        if (currentState != BowlingState.ReadyToBowl) return;

        EnterState(BowlingState.Bowling);
    }

    /// <summary>Called by BallLauncher when ball finishes.</summary>
    public void OnBallComplete()
    {
        EnterState(BowlingState.BallComplete);
    }


    private void EnterState(BowlingState newState)
    {
        currentState = newState;
        uiController?.OnStateChanged(newState);

        switch (newState)
        {
            case BowlingState.SelectingMode:
                currentMode = BowlingMode.None;
                meterStrength = 0f;
                break;

            case BowlingState.UsingMeter:
                bowlingMeter?.StartMeter();
                break;

            case BowlingState.ReadyToBowl:
                bowlingMeter?.StopMeter();
                break;

            case BowlingState.Bowling:
                ballLauncher.LaunchBall(currentMode, currentSide, meterStrength);
                break;

            case BowlingState.BallComplete:
                ResetForNextBall();
                break;
        }
    }

    private void ResetForNextBall()
    {
        ballLauncher?.ResetBall();

        // Allow marker movement again
        bounceMarker?.ResetMarker();
        bounceMarker?.ShowMarker();
        bowlingMeter?.ResetMeter();

        EnterState(BowlingState.SelectingSide);
    }
}