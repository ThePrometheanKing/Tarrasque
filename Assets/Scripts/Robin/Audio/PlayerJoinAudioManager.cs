using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJoinAudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource oneShotAudioSource;

    [Header("Join")]
    [SerializeField] private AudioClip joinClip;
    [SerializeField, Range(0f, 1f)] private float joinVolume = 1f;

    [Header("Leave")]
    [SerializeField] private AudioClip leaveClip;
    [SerializeField, Range(0f, 1f)] private float leaveVolume = 1f;

    [Header("Change Kingdom")]
    [SerializeField] private AudioClip changeKingdomClip;
    [SerializeField, Range(0f, 1f)] private float changeKingdomVolume = 1f;

    [Header("Start Game")]
    [SerializeField] private AudioClip startGameClip;
    [SerializeField, Range(0f, 1f)] private float startGameVolume = 1f;

    private int lastPlayerCount;
    private bool lastHasGameStarted;
    private bool initialized;

    private readonly Dictionary<Gamepad, PlayerIndentification> lastKingdomByGamepad = new Dictionary<Gamepad, PlayerIndentification>();

    private void Reset()
    {
        oneShotAudioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        CacheCurrentState();
        initialized = true;
    }

    private void Update()
    {
        if (CoopInputManager.Instance == null)
        {
            return;
        }

        if (!initialized)
        {
            CacheCurrentState();
            initialized = true;
            return;
        }

        bool currentHasGameStarted = CoopInputManager.Instance.hasGameStarted;

        if (currentHasGameStarted != lastHasGameStarted)
        {
            if (currentHasGameStarted)
            {
                PlayClip(startGameClip, startGameVolume);
            }

            lastHasGameStarted = currentHasGameStarted;
        }

        List<Gamepad> assignedGamepads = CoopInputManager.Instance.GetAssignedGamepads();
        int currentPlayerCount = assignedGamepads.Count;

        if (currentPlayerCount != lastPlayerCount)
        {
            if (currentPlayerCount > lastPlayerCount)
            {
                PlayClip(joinClip, joinVolume);
            }
            else
            {
                PlayClip(leaveClip, leaveVolume);
            }

            CacheCurrentState();
            return;
        }

        if (currentHasGameStarted)
        {
            return;
        }

        CheckForKingdomChange(assignedGamepads);
    }

    private void CheckForKingdomChange(List<Gamepad> assignedGamepads)
    {
        if (UIPlayerJoin.Instance == null)
        {
            return;
        }

        foreach (Gamepad gamepad in assignedGamepads)
        {
            if (gamepad == null)
            {
                continue;
            }

            PlayerJoinDataUI playerJoinDataUI = UIPlayerJoin.Instance.GetPlayerByGamepad(gamepad);

            if (playerJoinDataUI == null)
            {
                continue;
            }

            PlayerIndentification currentKingdom = playerJoinDataUI.GetPlayerKingdom();

            if (!lastKingdomByGamepad.TryGetValue(gamepad, out PlayerIndentification lastKingdom))
            {
                lastKingdomByGamepad[gamepad] = currentKingdom;
                continue;
            }

            if (currentKingdom == lastKingdom)
            {
                continue;
            }

            PlayClip(changeKingdomClip, changeKingdomVolume);
            lastKingdomByGamepad[gamepad] = currentKingdom;
        }
    }

    private void CacheCurrentState()
    {
        lastKingdomByGamepad.Clear();

        if (CoopInputManager.Instance == null)
        {
            lastPlayerCount = 0;
            lastHasGameStarted = false;
            return;
        }

        List<Gamepad> assignedGamepads = CoopInputManager.Instance.GetAssignedGamepads();

        lastPlayerCount = assignedGamepads.Count;
        lastHasGameStarted = CoopInputManager.Instance.hasGameStarted;

        if (UIPlayerJoin.Instance == null)
        {
            return;
        }

        foreach (Gamepad gamepad in assignedGamepads)
        {
            if (gamepad == null)
            {
                continue;
            }

            PlayerJoinDataUI playerJoinDataUI = UIPlayerJoin.Instance.GetPlayerByGamepad(gamepad);

            if (playerJoinDataUI == null)
            {
                continue;
            }

            lastKingdomByGamepad[gamepad] = playerJoinDataUI.GetPlayerKingdom();
        }
    }

    private void PlayClip(AudioClip clip, float clipVolume)
    {
        if (oneShotAudioSource == null || clip == null)
        {
            return;
        }

        oneShotAudioSource.PlayOneShot(clip, clipVolume);
    }
}