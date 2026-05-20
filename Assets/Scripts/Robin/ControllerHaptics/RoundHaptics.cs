using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RoundHaptics : MonoBehaviour
{
    [System.Serializable]
    private struct Pulse
    {
        [Range(0f, 1f)] public float low;
        [Range(0f, 1f)] public float high;
        public float duration;
    }

    public static bool IsCountdownActive { get; private set; }
    public static bool IsPriorityPulseActive { get; private set; }

    private static RoundHaptics instance;

    [Header("3 / 2 / 1")]
    [SerializeField] private Pulse numberPulse = new() { low = 0.65f, high = 1f, duration = 0.18f };

    [Header("GO")]
    [SerializeField] private Pulse goPulse = new() { low = 1f, high = 1f, duration = 0.45f };

    [Header("Horn Last Seconds")]
    [SerializeField] private Pulse hornPulse = new() { low = 0.45f, high = 0.85f, duration = 0.12f };
    [SerializeField] private Pulse hornFinalPulse = new() { low = 1f, high = 1f, duration = 0.4f };

    [Header("Buffer")]
    [SerializeField] private float priorityBufferTime = 0.05f;
    [SerializeField] private float countdownEndDelay = 0.2f;

    private readonly Dictionary<Gamepad, Coroutine> activeRumbles = new();
    private Coroutine priorityRoutine;
    private Coroutine countdownRoutine;

    private void Awake()
    {
        instance = this;
    }

    public static void PlayCountdownStep(string text)
    {
        if (instance == null || string.IsNullOrWhiteSpace(text))
            return;

        IsCountdownActive = true;

        text = text.Trim();

        if (text == "3" || text == "2" || text == "1")
        {
            instance.RumbleAllPriority(instance.numberPulse);
        }
        else if (text.Contains("GO"))
        {
            instance.RumbleAllPriority(instance.goPulse);
            instance.EndCountdownBlock(instance.goPulse.duration + instance.countdownEndDelay);
        }
    }

    public static void PlayHornSecond(int second)
    {
        if (instance == null || IsCountdownActive)
            return;

        instance.RumbleAllPriority(second <= 0 ? instance.hornFinalPulse : instance.hornPulse);
    }

    public static float GetPriorityBufferDelay()
    {
        if (instance == null || !IsPriorityPulseActive)
            return 0f;

        return instance.priorityBufferTime;
    }

    private void RumbleAllPriority(Pulse pulse)
    {
        StartPriorityBlock(pulse.duration + priorityBufferTime);

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad == null)
                continue;

            if (activeRumbles.TryGetValue(gamepad, out Coroutine routine) && routine != null)
                StopCoroutine(routine);

            activeRumbles[gamepad] = StartCoroutine(RumbleRoutine(gamepad, pulse));
        }
    }

    private IEnumerator RumbleRoutine(Gamepad gamepad, Pulse pulse)
    {
        gamepad.SetMotorSpeeds(pulse.low, pulse.high);

        yield return new WaitForSecondsRealtime(pulse.duration);

        gamepad.SetMotorSpeeds(0f, 0f);
        activeRumbles.Remove(gamepad);
    }

    private void StartPriorityBlock(float duration)
    {
        if (priorityRoutine != null)
            StopCoroutine(priorityRoutine);

        priorityRoutine = StartCoroutine(PriorityBlockRoutine(duration));
    }

    private IEnumerator PriorityBlockRoutine(float duration)
    {
        IsPriorityPulseActive = true;

        yield return new WaitForSecondsRealtime(duration);

        IsPriorityPulseActive = false;
        priorityRoutine = null;
    }

    private void EndCountdownBlock(float delay)
    {
        if (countdownRoutine != null)
            StopCoroutine(countdownRoutine);

        countdownRoutine = StartCoroutine(EndCountdownBlockRoutine(delay));
    }

    private IEnumerator EndCountdownBlockRoutine(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        IsCountdownActive = false;
        countdownRoutine = null;
    }

    private void OnDisable()
    {
        StopAll();
    }

    private void OnDestroy()
    {
        StopAll();
    }

    private void StopAll()
    {
        IsCountdownActive = false;
        IsPriorityPulseActive = false;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad != null)
                gamepad.SetMotorSpeeds(0f, 0f);
        }

        activeRumbles.Clear();
    }
}