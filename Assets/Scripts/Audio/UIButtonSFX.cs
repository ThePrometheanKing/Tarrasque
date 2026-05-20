using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonSFX : MonoBehaviour, ISelectHandler, IPointerClickHandler, ISubmitHandler
{
    [Header("Options")]
    [SerializeField] private bool playSelectOnSelect = true;
    [SerializeField] private bool playConfirmOnClick = true;
    [SerializeField] private float selectCooldown = 0.08f;
    [SerializeField] private float confirmCooldown = 0.08f;

    private static float lastSelectTime;
    private static float lastConfirmTime;

    public void OnSelect(BaseEventData eventData)
    {
        if (!playSelectOnSelect)
            return;

        if (Time.unscaledTime - lastSelectTime < selectCooldown)
            return;

        lastSelectTime = Time.unscaledTime;
        PlaySelect();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!playConfirmOnClick)
            return;

        PlayConfirmWithCooldown();
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (!playConfirmOnClick)
            return;

        PlayConfirmWithCooldown();
    }

    private void PlayConfirmWithCooldown()
    {
        if (Time.unscaledTime - lastConfirmTime < confirmCooldown)
            return;

        lastConfirmTime = Time.unscaledTime;
        PlayConfirm();
    }

    private void PlaySelect()
    {
        if (SoundManager.Instance == null)
            return;

        SoundManager.Instance.PlaySelectSfx();
    }

    private void PlayConfirm()
    {
        if (SoundManager.Instance == null)
            return;

        SoundManager.Instance.PlayConfirmSfx();
    }
}