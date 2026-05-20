using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class SelectionArrowSnap : MonoBehaviour
{
    [Header("Arrow")]
    [SerializeField] private RectTransform arrow;

    [System.Serializable]
    public class ArrowTarget
    {
        public Selectable selectable;
        public Vector2 offset;
    }

    [SerializeField] private List<ArrowTarget> targets;

    private Dictionary<Selectable, Vector2> lookup;
    private RectTransform arrowParent;

    void Awake()
    {
        lookup = new Dictionary<Selectable, Vector2>();

        foreach (var t in targets)
        {
            if (t.selectable != null)
                lookup[t.selectable] = t.offset;
        }

        arrowParent = arrow.parent as RectTransform;
        arrow.gameObject.SetActive(false);
    }

    void Update()
    {
        
        GameObject selectedObj = EventSystem.current?.currentSelectedGameObject;

        if (selectedObj == null)
        {
            arrow.gameObject.SetActive(false);
            return;
        }

        Selectable selectable = selectedObj.GetComponentInParent<Selectable>();

        if (selectable == null || !lookup.TryGetValue(selectable, out Vector2 offset))
        {
            arrow.gameObject.SetActive(false);
            return;
        }

        RectTransform target = selectable.GetComponent<RectTransform>();
        if (target == null)
        {
            arrow.gameObject.SetActive(false);
            return;
        }

        Vector3 worldPos = target.position;
        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, worldPos);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            arrowParent,
            screenPos,
            null,
            out Vector2 localPos
        );

        arrow.anchoredPosition = localPos + offset;
        arrow.gameObject.SetActive(true);
    }
}