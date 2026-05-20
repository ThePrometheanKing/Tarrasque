using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class PressToBeginBlink : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI pressText;
    [SerializeField] private Image pressImage;

    [SerializeField] private float fadeDuration = 0.8f;
    [SerializeField] private float minAlpha = 0.15f;

    private void Start()
    {
        BlinkElement(pressText.DOFade(minAlpha, fadeDuration));
        BlinkElement(pressImage.DOFade(minAlpha, fadeDuration));
    }

    private void BlinkElement(Tween tween)
    {
        tween
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}