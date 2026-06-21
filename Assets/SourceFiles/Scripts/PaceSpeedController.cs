using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using StarterAssets;

public class PaceSpeedController : MonoBehaviour
{
    private ThirdPersonController controller;
    private StarterAssetsInputs inputs;
    private int paceSecondsPerKm = 720;
    private float paceChangeTimer;
    private bool isRunMode;

    private const int PaceStepSeconds = 5;
    private const int RunMinPaceSeconds = 480;
    private const int MinPaceSeconds = 180;
    private const int MaxPaceSeconds = 3600;

    [SerializeField] private float paceChangeInterval = 0.5f;

    void Awake()
    {
        controller = GetComponent<ThirdPersonController>();
        inputs = GetComponent<StarterAssetsInputs>();
    }

    void Start()
    {
        if (controller != null)
            paceSecondsPerKm = Mathf.RoundToInt(1000f / controller.MoveSpeed);

        isRunMode = paceSecondsPerKm <= RunMinPaceSeconds;
        ApplyPace();
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (isRunMode)
                ChangePace(-PaceStepSeconds);
            else
                EnterRunMode();

            paceChangeTimer = 0f;
            return;
        }

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            ChangePace(PaceStepSeconds);
            paceChangeTimer = 0f;
            return;
        }

        int delta = 0;
        if (Keyboard.current.upArrowKey.isPressed && isRunMode)
            delta = -PaceStepSeconds;
        else if (Keyboard.current.downArrowKey.isPressed)
            delta = PaceStepSeconds;

        if (delta == 0)
        {
            paceChangeTimer = 0f;
            return;
        }

        paceChangeTimer += Time.deltaTime;
        if (paceChangeTimer < paceChangeInterval) return;
        paceChangeTimer = 0f;

        ChangePace(delta);
#endif
    }

    void EnterRunMode()
    {
        isRunMode = true;
        paceSecondsPerKm = Mathf.Min(paceSecondsPerKm, RunMinPaceSeconds);
        ApplyPace();
    }

    void ChangePace(int deltaSeconds)
    {
        paceSecondsPerKm = Mathf.Clamp(paceSecondsPerKm + deltaSeconds, MinPaceSeconds, MaxPaceSeconds);

        if (paceSecondsPerKm > RunMinPaceSeconds)
            isRunMode = false;
        else if (isRunMode)
            paceSecondsPerKm = Mathf.Clamp(paceSecondsPerKm, MinPaceSeconds, RunMinPaceSeconds);

        ApplyPace();
    }

    void ApplyPace()
    {
        if (controller == null) return;

        float speedMps = 1000f / paceSecondsPerKm;

        if (isRunMode)
        {
            controller.SprintSpeed = speedMps;
            if (inputs != null)
                inputs.sprint = true;
        }
        else
        {
            controller.MoveSpeed = speedMps;
            if (inputs != null)
                inputs.sprint = false;
        }
    }
}
