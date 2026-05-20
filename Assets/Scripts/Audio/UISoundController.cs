using UnityEngine;
using UnityEngine.EventSystems;

public class UISoundController : MonoBehaviour
{
    private GameObject lastSelected;
    private float lastSoundTime;

    [Header("Settings")]
    [Tooltip("Minimum time between UI sounds to prevent spam/double triggers")]
    public float soundCooldown = 0.05f;

    [Tooltip("Play hover sounds (mouse only)")]
    public bool enableHoverSound = true;

    void Update()
    {
        HandleSelectionSound();
        HandleCancelSound();
    }

    void HandleSelectionSound()
    {
        if (EventSystem.current == null) return;

        GameObject current = EventSystem.current.currentSelectedGameObject;

        if (current != null && current != lastSelected)
        {
            PlayWithCooldown(() => SoundManager.Instance.PlaySelectSfx());
            lastSelected = current;
        }
    }

    void HandleCancelSound()
    {
        // Old Input System ("Cancel" = Escape / B button by default)
        if (Input.GetButtonDown("Cancel"))
        {
            PlayWithCooldown(() => SoundManager.Instance.PlayReturnSfx());
        }
    }

    void PlayWithCooldown(System.Action playAction)
    {
        if (Time.unscaledTime - lastSoundTime < soundCooldown) return;

        playAction?.Invoke();
        lastSoundTime = Time.unscaledTime;
    }
}