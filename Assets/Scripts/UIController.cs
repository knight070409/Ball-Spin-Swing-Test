using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Drives all UI panel/button visibility based on BowlingManager state.
/// Also wires button callbacks.
/// </summary>
public class UIController : MonoBehaviour
{

    [Header("Direction Buttons")]
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;

    [Header("Mode Buttons")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button swingButton;

    [Header("Meter")]
    [SerializeField] private GameObject meterPanel;       // The whole meter UI panel
    [SerializeField] private Button meterStopButton;  // Player presses this to stop meter

    [Header("Bowl Button")]
    [SerializeField] private Button bowlButton;


    private void Awake()
    {
        WireButtonCallbacks();
    }

    public void OnStateChanged(BowlingManager.BowlingState state)
    {
        //Reset all first
        SetDirectionButtons(false);
        SetModeButtons(false);
        SetMeterPanel(true);
        SetBowlButton(true);

        switch (state)
        {
            case BowlingManager.BowlingState.SelectingSide:
                SetDirectionButtons(true);
                break;

            case BowlingManager.BowlingState.SelectingMode:
                SetModeButtons(true);
                break;

            case BowlingManager.BowlingState.UsingMeter:
                SetMeterPanel(true);
                break;

            case BowlingManager.BowlingState.ReadyToBowl:
                SetBowlButton(true);
                break;

            case BowlingManager.BowlingState.Bowling:
                break;

            case BowlingManager.BowlingState.BallComplete:
                break;
        }
    }


    private void WireButtonCallbacks()
    {
        leftButton?.onClick.AddListener(() => BowlingManager.Instance.OnSideSelected(true));
        rightButton?.onClick.AddListener(() => BowlingManager.Instance.OnSideSelected(false));

        spinButton?.onClick.AddListener(() => BowlingManager.Instance.OnSpinSelected());
        swingButton?.onClick.AddListener(() => BowlingManager.Instance.OnSwingSelected());

        // Meter stop: player presses Bowl button again (or a separate stop button)
        meterStopButton?.onClick.AddListener(() => FindObjectOfType<BowlingMeter>()?.OnMeterButtonPressed());

        bowlButton?.onClick.AddListener(() => BowlingManager.Instance.OnBowlButtonPressed());
    }

    private void SetDirectionButtons(bool show)
    {
        leftButton?.gameObject.SetActive(show);
        rightButton?.gameObject.SetActive(show);
    }

    private void SetModeButtons(bool show)
    {
        spinButton?.gameObject.SetActive(show);
        swingButton?.gameObject.SetActive(show);
    }

    private void SetMeterPanel(bool show)
    {
        meterPanel?.SetActive(show);
    }

    private void SetBowlButton(bool show)
    {
        bowlButton?.gameObject.SetActive(show);
    }
}