using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonBackAction : MonoBehaviour, IPointerClickHandler, ISubmitHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        PlayReturn();
    }

    public void OnSubmit(BaseEventData eventData)
    {
        PlayReturn();
    }

    private void PlayReturn()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayReturnSfx();
    }
}