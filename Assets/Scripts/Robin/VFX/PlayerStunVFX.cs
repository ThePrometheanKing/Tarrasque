using UnityEngine;

public class PlayerStunVFX : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PartyController partyController;
    [SerializeField] private GameObject stunVFX;

    private PlayerData playerData;

    private bool isVFXActive;
    private bool hasAppliedMaterial;

    private void Reset()
    {
        partyController = GetComponentInParent<PartyController>();
    }

    private void Awake()
    {
        if (partyController == null)
            partyController = GetComponentInParent<PartyController>();

        playerData = GetComponentInParent<PlayerData>();

        SetVFX(false);
    }

    private void OnEnable()
    {
        SetVFX(false);
        hasAppliedMaterial = false;
    }

    private void Update()
    {
        if (partyController == null || stunVFX == null)
            return;

        if (!hasAppliedMaterial)
        {
            ApplyPlayerMaterial();
            hasAppliedMaterial = true;
        }

        SetVFX(partyController.GetIsHarpooned());
    }

    private void OnDisable()
    {
        SetVFX(false);
    }

    private void SetVFX(bool active)
    {
        if (stunVFX == null)
            return;

        if (isVFXActive == active)
            return;

        isVFXActive = active;
        stunVFX.SetActive(active);
    }

    private void ApplyPlayerMaterial()
    {
        if (playerData == null)
            return;

        var kingdom = playerData.GetKingdom();
        if (kingdom == null || kingdom.stunMaterial == null)
            return;

        foreach (var renderer in stunVFX.GetComponentsInChildren<Renderer>())
        {
            renderer.material = new Material(kingdom.stunMaterial);
        }
    }
}