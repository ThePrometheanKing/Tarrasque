using UnityEngine;

public class UIAudioInputManager : MonoBehaviour
{
    [SerializeField] private GameObject optionsMenuUI;
    [SerializeField] private MainMenu mainMenu;

    private void Update()
    {
        if (!Input.GetButtonDown("Cancel"))
            return;

        if (optionsMenuUI == null || mainMenu == null)
            return;

        if (!optionsMenuUI.activeInHierarchy)
            return;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayReturnSfx();

        mainMenu.Back();
    }
}