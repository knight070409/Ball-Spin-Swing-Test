using UnityEngine;

/// <summary>
/// Root game manager — sits on the GameManager GameObject in hierarchy.
/// Holds references to all subsystems.
/// In a larger project this could handle score, overs, innings, etc.
/// For now it ensures all systems are initialized in the right order.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Core Systems")]
    [SerializeField] private BowlingManager bowlingManager;
    [SerializeField] private BallLauncher ballLauncher;
    [SerializeField] private BounceMarker bounceMarker;
    [SerializeField] private BowlingMeter bowlingMeter;
    [SerializeField] private UIController uiController;

    [Header("Game Settings")]
    [SerializeField] private int totalOvers = 2;
    [SerializeField] private int ballsPerOver = 6;

    private int currentOver = 1;
    private int currentBall = 0;

    private void Awake()
    {
        ValidateReferences();
        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        Debug.Log($"[GameManager] Game started. Overs: {totalOvers}, Balls per over: {ballsPerOver}");
    }

    public void RegisterBallDelivered()
    {
        currentBall++;
        if (currentBall >= ballsPerOver)
        {
            currentBall = 0;
            currentOver++;
            Debug.Log($"[GameManager] Over! Now over {currentOver}");

            /*if (_currentOver > totalOvers)
            {
                Debug.Log("[GameManager] All overs bowled. Innings complete.");
                // TODO: Trigger innings-end flow
            }*/
        }
    }

    private void ValidateReferences()
    {
        if (bowlingManager == null) Debug.LogError("[GameManager] BowlingManager not assigned!");
        if (ballLauncher == null) Debug.LogError("[GameManager] BallLauncher not assigned!");
        if (bounceMarker == null) Debug.LogError("[GameManager] BounceMarker not assigned!");
        if (bowlingMeter == null) Debug.LogError("[GameManager] BowlingMeter not assigned!");
        if (uiController == null) Debug.LogError("[GameManager] UIController not assigned!");
    }
}