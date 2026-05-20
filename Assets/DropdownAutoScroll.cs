using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DropdownAutoScroll : MonoBehaviour
{
    private ScrollRect scrollRect;
    private RectTransform contentPanel;

    void Start()
    {
        scrollRect = GetComponent<ScrollRect>();
        contentPanel = scrollRect.content;
    }

    void Update()
    {
        GameObject selected = EventSystem.current.currentSelectedGameObject;

        if (selected == null) return;
        if (!selected.transform.IsChildOf(contentPanel)) return;

        RectTransform selectedRect = selected.GetComponent<RectTransform>();
        if (selectedRect == null) return;

        Canvas.ForceUpdateCanvases();

        float contentHeight = contentPanel.rect.height;
        float viewportHeight = scrollRect.viewport.rect.height;

        // Position of selected item within content
        float itemY = Mathf.Abs(selectedRect.anchoredPosition.y);

        // Center the selected item slightly better
        float itemHeight = selectedRect.rect.height;
        float targetY = itemY - (viewportHeight * 0.5f) + (itemHeight * 0.5f);

        // Convert into normalized scroll position
        float scrollableHeight = contentHeight - viewportHeight;

        if (scrollableHeight <= 0f)
            return;

        float normalized = Mathf.Clamp01(targetY / scrollableHeight);

        scrollRect.verticalNormalizedPosition = normalized;
    }
}