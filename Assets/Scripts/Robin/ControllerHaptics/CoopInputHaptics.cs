using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CoopInputHaptics : MonoBehaviour
{
    [System.Serializable]
    private struct Pulse
    {
        [Range(0f, 1f)] public float low;
        [Range(0f, 1f)] public float high;
        public float duration;
    }

    [Header("Reference")]
    [SerializeField] private CoopInputManager coopInputManager;

    [Header("Join Local")]
    [SerializeField] private Pulse joinPulse = new() { low = 0.35f, high = 0.65f, duration = 0.12f };

    [Header("Kingdom Change Local")]
    [SerializeField] private Pulse kingdomPulse = new() { low = 0.18f, high = 0.45f, duration = 0.08f };

    private readonly List<Gamepad> knownGamepads = new();

    private void Awake()
    {
        coopInputManager ??= GetComponent<CoopInputManager>();
        coopInputManager ??= CoopInputManager.Instance;
    }

    private void Start()
    {
        if (coopInputManager == null)
            return;

        List<Gamepad> pads = coopInputManager.GetAssignedGamepads();

        for (int i = 0; i < pads.Count; i++)
        {
            if (pads[i] != null && !knownGamepads.Contains(pads[i]))
                knownGamepads.Add(pads[i]);
        }
    }

    private void Update()
    {
        if (coopInputManager == null || RoundHaptics.IsCountdownActive)
            return;

        List<Gamepad> pads = coopInputManager.GetAssignedGamepads();

        CheckJoin(pads);
        CheckKingdomChange(pads);
        RemoveLeftPads(pads);
    }

    private void CheckJoin(List<Gamepad> pads)
    {
        for (int i = 0; i < pads.Count; i++)
        {
            Gamepad pad = pads[i];

            if (pad == null || knownGamepads.Contains(pad))
                continue;

            knownGamepads.Add(pad);
            Rumble(pad, joinPulse);
        }
    }

    private void CheckKingdomChange(List<Gamepad> pads)
    {
        if (coopInputManager.hasGameStarted || Gamepad.current == null)
            return;

        Gamepad pad = Gamepad.current;

        if (!pads.Contains(pad))
            return;

        if (pad.leftShoulder.wasReleasedThisFrame || pad.rightShoulder.wasReleasedThisFrame)
            Rumble(pad, kingdomPulse);
    }

    private void RemoveLeftPads(List<Gamepad> pads)
    {
        for (int i = knownGamepads.Count - 1; i >= 0; i--)
        {
            if (!pads.Contains(knownGamepads[i]))
                knownGamepads.RemoveAt(i);
        }
    }

    private void Rumble(Gamepad pad, Pulse pulse)
    {
        if (pad != null)
            StartCoroutine(RumbleRoutine(pad, pulse));
    }

    private IEnumerator RumbleRoutine(Gamepad pad, Pulse pulse)
    {
        pad.SetMotorSpeeds(pulse.low, pulse.high);
        yield return new WaitForSecondsRealtime(pulse.duration);

        if (!RoundHaptics.IsCountdownActive)
            pad.SetMotorSpeeds(0f, 0f);
    }

    private void OnDisable()
    {
        if (!RoundHaptics.IsCountdownActive)
            StopAll();
    }

    private void OnDestroy()
    {
        if (!RoundHaptics.IsCountdownActive)
            StopAll();
    }

    private void StopAll()
    {
        for (int i = 0; i < knownGamepads.Count; i++)
        {
            if (knownGamepads[i] != null)
                knownGamepads[i].SetMotorSpeeds(0f, 0f);
        }
    }
}