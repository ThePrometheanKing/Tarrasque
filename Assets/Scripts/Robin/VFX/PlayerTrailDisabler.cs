using System.Collections.Generic;
using UnityEngine;

public class PlayerTrailDisabler : MonoBehaviour
{
    [Header("Auto Find")]
    [SerializeField] private bool autoFindRenderers = true;
    [SerializeField] private bool autoFindTrails = true;

    [Header("Watched Player Renderers")]
    [Tooltip("If all these renderers are hidden, trails will be disabled and cleared.")]
    [SerializeField] private List<Renderer> watchedRenderers = new();

    [Header("Trails To Disable")]
    [SerializeField] private List<TrailRenderer> trailRenderers = new();

    [Header("Behaviour")]
    [SerializeField] private bool clearTrailsWhenHidden = true;

    private bool trailsAreActive = true;

    private void Awake()
    {
        if (autoFindRenderers)
            CacheRenderers();

        if (autoFindTrails)
            CacheTrails();

        UpdateTrails(true);
    }

    private void LateUpdate()
    {
        UpdateTrails(false);
    }

    private void CacheRenderers()
    {
        watchedRenderers.Clear();

        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer r = renderers[i];

            if (r == null)
                continue;

            if (r is TrailRenderer)
                continue;

            if (r is ParticleSystemRenderer)
                continue;

            watchedRenderers.Add(r);
        }
    }

    private void CacheTrails()
    {
        trailRenderers.Clear();
        trailRenderers.AddRange(GetComponentsInChildren<TrailRenderer>(true));
    }

    private void UpdateTrails(bool force)
    {
        bool playerVisualsVisible = HasAnyVisibleWatchedRenderer();

        if (!force && trailsAreActive == playerVisualsVisible)
            return;

        trailsAreActive = playerVisualsVisible;

        for (int i = 0; i < trailRenderers.Count; i++)
        {
            TrailRenderer trail = trailRenderers[i];

            if (trail == null)
                continue;

            trail.emitting = playerVisualsVisible;
            trail.enabled = playerVisualsVisible;

            if (!playerVisualsVisible && clearTrailsWhenHidden)
                trail.Clear();
        }
    }

    private bool HasAnyVisibleWatchedRenderer()
    {
        for (int i = 0; i < watchedRenderers.Count; i++)
        {
            Renderer r = watchedRenderers[i];

            if (r == null)
                continue;

            if (r.enabled && r.gameObject.activeInHierarchy)
                return true;
        }

        return false;
    }
}