using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIPlayerJoin : MonoBehaviour
{
    [SerializeField] private GameObject parentObject;
    [SerializeField] private List<PlayerJoinDataUI> joinDataList = new List<PlayerJoinDataUI>();

    public static UIPlayerJoin Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void NewPlayerJoined(string playerName, Gamepad newGamepad, PlayerIndentification newKingdom)
    {
        foreach (var joinData in joinDataList)
        {
            if (!joinData.isAssigned)
            {
                joinData.SetPlayerData(playerName, newGamepad);
                joinData.SetPlayerKingdom(newKingdom);

                PlayJoinShake(joinData);
                break;
            }
        }
    }

    public PlayerIndentification PlayerLeft(Gamepad newGamepad)
    {
        foreach (var joinData in joinDataList)
        {
            if (joinData.isAssigned && joinData.AssignedGamepad == newGamepad)
            {
                PlayerIndentification kingdom = joinData.GetPlayerKingdom();
                joinData.PlayerLeft();
                return kingdom;
            }
        }

        return null;
    }

    public void PlayerChangedKingdom(Gamepad newGamepad, PlayerIndentification newKingdom)
    {
        foreach (var joinData in joinDataList)
        {
            if (joinData.isAssigned && joinData.AssignedGamepad == newGamepad)
            {
                joinData.SetPlayerKingdom(newKingdom);
                PlayJoinShake(joinData);
                break;
            }
        }
    }

    public PlayerJoinDataUI GetPlayerByGamepad(Gamepad playerGamepad)
    {
        foreach (var joinData in joinDataList)
        {
            if (joinData.isAssigned && joinData.AssignedGamepad == playerGamepad)
                return joinData;
        }

        return null;
    }

    public void DeactivateJoinPanel()
    {
        parentObject.SetActive(false);
        RoundManager.Instance.BeginRound();
    }

    private static void PlayJoinShake(PlayerJoinDataUI joinData)
    {
        if (joinData == null)
            return;

        JoinEmblemShake shake = joinData.GetComponentInChildren<JoinEmblemShake>(true);

        if (shake != null)
            shake.PlayShake();
    }
}