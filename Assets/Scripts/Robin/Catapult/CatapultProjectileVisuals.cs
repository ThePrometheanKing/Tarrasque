using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatapultProjectileVisuals : MonoBehaviour
{
    [Header("Match Start")]
    [SerializeField] private bool waitForMatchStart = true;
    [SerializeField] private float matchStartCheckInterval = 0.25f;

    [Header("Timing")]
    [SerializeField] private float startDelay = 1f;
    [SerializeField] private float minSpawnDelay = 2f;
    [SerializeField] private float maxSpawnDelay = 4f;
    [SerializeField] private float fallSpeed = 8f;
    [SerializeField] private float lastChanceWarningTime = 0.5f;

    [Header("Spawn Limit")]
    [SerializeField] private int maxSpawnPairs = 4;
    [SerializeField] private bool stopWhenMaxSpawnReached = true;
    [SerializeField] private bool debugSpawnLimit;

    [Header("Area")]
    [SerializeField] private Transform areaCenter;
    [SerializeField] private Vector2 areaSize = new(8f, 8f);
    [SerializeField] private float groundY = 0f;
    [SerializeField] private float spawnHeightY = 10f;
    [SerializeField] private float shadowYOffset = 0f;

    [Header("Protected Spawn Points")]
    [SerializeField] private List<string> protectedSpawnPointNames = new();
    [SerializeField] private float protectedSpawnRadius = 3f;
    [SerializeField] private bool logMissingProtectedSpawnPoints = true;

    [Header("Spacing")]
    [SerializeField] private float minDistanceBetweenSpawns = 2f;
    [SerializeField] private int maxSpawnPickAttempts = 12;

    [Header("Shadow")]
    [SerializeField] private SpriteRenderer shadowPrefab;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite warningSprite;
    [SerializeField] private Vector3 shadowFlatRotation = new(90f, 0f, 0f);
    [SerializeField] private bool randomizeShadowYRotation = true;
    [SerializeField] private float minShadowYRotation = 0f;
    [SerializeField] private float maxShadowYRotation = 360f;
    [SerializeField] private float minScale = 0.25f;
    [SerializeField] private float maxScale = 1.4f;
    [SerializeField] private Color shadowColor = new(1f, 1f, 1f, 0.25f);
    [SerializeField] private float finalAlpha = 0.9f;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private AnimationCurve alphaCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Projectile")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileStartY = 10f;
    [SerializeField] private bool randomizeProjectileYRotation;
    [SerializeField] private float minProjectileYRotation = 0f;
    [SerializeField] private float maxProjectileYRotation = 360f;

    [Header("Hierarchy")]
    [SerializeField] private bool parentSpawnedObjectsToThisSpawner = true;

    private readonly List<Transform> protectedPoints = new();
    private readonly List<Transform> occupiedGroups = new();

    private Coroutine loopRoutine;
    private bool isPlaying;
    private bool spawnLimitReached;
    private int spawnedPairs;

    private bool HasSpawnLimit => stopWhenMaxSpawnReached && maxSpawnPairs > 0;
    private bool CanSpawnMore => !HasSpawnLimit || spawnedPairs < maxSpawnPairs;

    private void Awake()
    {
        CacheProtectedPoints();
        ClearOwnedGroups();
    }

    private void OnEnable()
    {
        CacheProtectedPoints();

        occupiedGroups.Clear();
        isPlaying = false;
        spawnLimitReached = false;
        spawnedPairs = 0;

        RestartLoop();
    }

    private void OnDisable()
    {
        StopLoop();

        occupiedGroups.Clear();
        isPlaying = false;
    }

    private void RestartLoop()
    {
        StopLoop();
        loopRoutine = StartCoroutine(Loop());
    }

    private void StopLoop()
    {
        if (loopRoutine != null)
            StopCoroutine(loopRoutine);

        loopRoutine = null;
    }

    private IEnumerator Loop()
    {
        if (waitForMatchStart)
        {
            while (isActiveAndEnabled && !HasMatchStarted())
                yield return new WaitForSeconds(matchStartCheckInterval);
        }

        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        while (isActiveAndEnabled && CanSpawnMore)
        {
            CleanupDeadGroups();

            if (!isPlaying && TryGetValidGroundPosition(out Vector3 groundPos))
                yield return PlayWarningAndSpawn(groundPos);

            if (!CanSpawnMore)
                break;

            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return delay > 0f ? new WaitForSeconds(delay) : null;
        }

        HandleSpawnLimitReached();
    }

    private static bool HasMatchStarted()
    {
        return FindObjectsByType<PlayerData>(FindObjectsSortMode.None).Length > 0;
    }

    private IEnumerator PlayWarningAndSpawn(Vector3 groundPos)
    {
        if (!CanSpawnMore)
            yield break;

        isPlaying = true;

        Transform group = CreateGroup(groundPos);
        SpriteRenderer shadow = SpawnShadow(groundPos, group);

        if (!shadow)
        {
            DestroyGroup(group);
            isPlaying = false;
            yield break;
        }

        yield return AnimateShadow(shadow);

        if (SpawnProjectile(groundPos, group))
        {
            occupiedGroups.Add(group);
            RegisterSpawnPair();
        }
        else
        {
            DestroyGroup(group);
        }

        if (lastChanceWarningTime > 0f)
            yield return new WaitForSeconds(lastChanceWarningTime);

        isPlaying = false;
    }

    private IEnumerator AnimateShadow(SpriteRenderer shadow)
    {
        float duration = Mathf.Max(0.01f, spawnHeightY - groundY) / Mathf.Max(0.01f, fallSpeed);
        float timer = 0f;

        while (timer < duration)
        {
            if (!shadow)
            {
                isPlaying = false;
                yield break;
            }

            timer += Time.deltaTime;
            float p = Mathf.Clamp01(timer / duration);

            shadow.transform.localScale = Vector3.one * Mathf.Lerp(minScale, maxScale, scaleCurve.Evaluate(p));

            Color c = shadowColor;
            c.a = Mathf.Lerp(shadowColor.a, finalAlpha, alphaCurve.Evaluate(p));
            shadow.color = c;

            yield return null;
        }

        if (!shadow)
            yield break;

        shadow.transform.localScale = Vector3.one * maxScale;

        Color finalColor = shadowColor;
        finalColor.a = finalAlpha;

        shadow.color = finalColor;
        shadow.sprite = warningSprite ? warningSprite : normalSprite;
    }

    private Transform CreateGroup(Vector3 groundPos)
    {
        GameObject group = new("CatapultSpawnGroup");
        group.transform.position = new Vector3(groundPos.x, groundY, groundPos.z);

        if (parentSpawnedObjectsToThisSpawner)
            group.transform.SetParent(transform, true);

        group.AddComponent<CatapultSpawnGroupMarker>().SetOwner(this);

        return group.transform;
    }

    private SpriteRenderer SpawnShadow(Vector3 groundPos, Transform parent)
    {
        if (!shadowPrefab)
            return null;

        Vector3 pos = new(groundPos.x, groundY + shadowYOffset, groundPos.z);
        SpriteRenderer shadow = Instantiate(shadowPrefab, pos, GetShadowRotation(), parent);

        shadow.sprite = normalSprite;
        shadow.transform.localScale = Vector3.one * minScale;
        shadow.color = shadowColor;

        return shadow;
    }

    private bool SpawnProjectile(Vector3 groundPos, Transform parent)
    {
        if (!projectilePrefab)
            return false;

        Vector3 pos = new(groundPos.x, projectileStartY, groundPos.z);
        Instantiate(projectilePrefab, pos, GetProjectileRotation(), parent);

        return true;
    }

    private Quaternion GetShadowRotation()
    {
        float y = randomizeShadowYRotation
            ? Random.Range(minShadowYRotation, maxShadowYRotation)
            : 0f;

        return Quaternion.Euler(
            shadowFlatRotation.x,
            shadowFlatRotation.y + y,
            shadowFlatRotation.z
        );
    }

    private Quaternion GetProjectileRotation()
    {
        float y = randomizeProjectileYRotation
            ? Random.Range(minProjectileYRotation, maxProjectileYRotation)
            : 0f;

        return Quaternion.Euler(0f, y, 0f);
    }

    private bool TryGetValidGroundPosition(out Vector3 groundPos)
    {
        int attempts = Mathf.Max(1, maxSpawnPickAttempts);

        for (int i = 0; i < attempts; i++)
        {
            Vector3 p = GetRandomGroundPosition();

            if (IsValidSpawnPosition(p))
            {
                groundPos = p;
                return true;
            }
        }

        groundPos = default;
        return false;
    }

    private Vector3 GetRandomGroundPosition()
    {
        Vector3 c = areaCenter ? areaCenter.position : transform.position;

        return new Vector3(
            Random.Range(c.x - areaSize.x * 0.5f, c.x + areaSize.x * 0.5f),
            groundY,
            Random.Range(c.z - areaSize.y * 0.5f, c.z + areaSize.y * 0.5f)
        );
    }

    private bool IsValidSpawnPosition(Vector3 candidate)
    {
        Vector2 xz = ToXZ(candidate);
        return !IsInsideProtectedArea(xz) && !IsTooCloseToOccupiedGroup(xz);
    }

    private bool IsInsideProtectedArea(Vector2 candidateXZ)
    {
        float radiusSqr = protectedSpawnRadius * protectedSpawnRadius;

        for (int i = protectedPoints.Count - 1; i >= 0; i--)
        {
            Transform point = protectedPoints[i];

            if (!point)
            {
                protectedPoints.RemoveAt(i);
                continue;
            }

            if ((candidateXZ - ToXZ(point.position)).sqrMagnitude <= radiusSqr)
                return true;
        }

        return false;
    }

    private bool IsTooCloseToOccupiedGroup(Vector2 candidateXZ)
    {
        float minSqr = minDistanceBetweenSpawns * minDistanceBetweenSpawns;

        for (int i = occupiedGroups.Count - 1; i >= 0; i--)
        {
            Transform group = occupiedGroups[i];

            if (!group)
            {
                occupiedGroups.RemoveAt(i);
                continue;
            }

            if ((candidateXZ - ToXZ(group.position)).sqrMagnitude < minSqr)
                return true;
        }

        return false;
    }

    private void CacheProtectedPoints()
    {
        protectedPoints.Clear();

        for (int i = 0; i < protectedSpawnPointNames.Count; i++)
        {
            string pointName = protectedSpawnPointNames[i];

            if (string.IsNullOrWhiteSpace(pointName))
                continue;

            GameObject found = GameObject.Find(pointName);

            if (found)
                protectedPoints.Add(found.transform);
            else if (logMissingProtectedSpawnPoints)
                Debug.LogWarning($"{name}: Protected spawn point named '{pointName}' was not found.", this);
        }
    }

    private void RegisterSpawnPair()
    {
        spawnedPairs++;

        if (debugSpawnLimit)
            Debug.Log($"[CatapultProjectileVisuals] Spawned {spawnedPairs}/{GetSpawnLimitLabel()}.", this);

        HandleSpawnLimitReached();
    }

    private void HandleSpawnLimitReached()
    {
        if (!HasSpawnLimit || spawnLimitReached || spawnedPairs < maxSpawnPairs)
            return;

        spawnLimitReached = true;
        StopLoop();

        if (debugSpawnLimit)
            Debug.Log($"[CatapultProjectileVisuals] Max spawn reached: {spawnedPairs}/{maxSpawnPairs}.", this);
    }

    private string GetSpawnLimitLabel()
    {
        return HasSpawnLimit ? maxSpawnPairs.ToString() : "Unlimited";
    }

    private void CleanupDeadGroups()
    {
        for (int i = occupiedGroups.Count - 1; i >= 0; i--)
        {
            if (!occupiedGroups[i])
                occupiedGroups.RemoveAt(i);
        }
    }

    private void ClearOwnedGroups()
    {
        CatapultSpawnGroupMarker[] groups = FindObjectsByType<CatapultSpawnGroupMarker>(FindObjectsSortMode.None);

        for (int i = 0; i < groups.Length; i++)
        {
            if (groups[i] && groups[i].Owner == this)
                Destroy(groups[i].gameObject);
        }

        occupiedGroups.Clear();
        isPlaying = false;
        spawnLimitReached = false;
        spawnedPairs = 0;
    }

    private static Vector2 ToXZ(Vector3 p)
    {
        return new Vector2(p.x, p.z);
    }

    private static void DestroyGroup(Transform group)
    {
        if (group)
            Destroy(group.gameObject);
    }
}

public sealed class CatapultSpawnGroupMarker : MonoBehaviour
{
    public CatapultProjectileVisuals Owner { get; private set; }

    public void SetOwner(CatapultProjectileVisuals owner)
    {
        Owner = owner;
    }
}