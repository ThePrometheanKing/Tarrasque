using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuUI;
    [SerializeField] private GameObject optionsMenuUI;
    [SerializeField] private GameObject controlMenuUI;

    [Header("Images hidden only in Controls")]
    [SerializeField] private GameObject imageLeft;
    [SerializeField] private GameObject imageRight;

    [Header("First Controller Selection")]
    [SerializeField] private GameObject firstMainMenuSelection;
    [SerializeField] private GameObject firstOptionsSelection;
    [SerializeField] private GameObject firstControlsSelection;

    private Coroutine selectRoutine;

    private enum MenuPanel
    {
        Main,
        Options,
        Controls
    }

    private MenuPanel currentPanel;

    private void Start()
    {
        ShowMainMenu();
    }

    private void Update()
    {
        if (!Input.GetButtonDown("Cancel"))
            return;

        if (currentPanel == MenuPanel.Controls)
        {
            PlayReturnSfx();
            ShowOptionsMenu();
            return;
        }

        if (currentPanel == MenuPanel.Options)
        {
            PlayReturnSfx();
            ShowMainMenu();
        }
    }

    public void Options()
    {
        ShowOptionsMenu();
    }

    public void Controls()
    {
        ShowControlsMenu();
    }

    public void Back()
    {
        ShowMainMenu();
    }

    public void Return()
    {
        ShowOptionsMenu();
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ShowMainMenu()
    {
        currentPanel = MenuPanel.Main;

        EventSystem.current?.SetSelectedGameObject(null); 

        SetPanels(true, false, false);
        SetImagesVisible(true);
        SelectStable(firstMainMenuSelection);
    }

    private void ShowOptionsMenu()
    {
        currentPanel = MenuPanel.Options;

        SetPanels(false, true, false);
        SetImagesVisible(true);
        SelectStable(firstOptionsSelection);
    }

    private void ShowControlsMenu()
    {
        currentPanel = MenuPanel.Controls;

        SetPanels(false, false, true);
        SetImagesVisible(false);
        SelectStable(firstControlsSelection);
    }

    private void SetPanels(bool main, bool options, bool controls)
    {
        if (mainMenuUI != null)
            mainMenuUI.SetActive(main);

        if (optionsMenuUI != null)
            optionsMenuUI.SetActive(options);

        if (controlMenuUI != null)
            controlMenuUI.SetActive(controls);
    }

    private void SetImagesVisible(bool visible)
    {
        if (imageLeft != null)
            imageLeft.SetActive(visible);

        if (imageRight != null)
            imageRight.SetActive(visible);
    }

    private void SelectStable(GameObject target)
    {
        if (selectRoutine != null)
            StopCoroutine(selectRoutine);

        selectRoutine = StartCoroutine(SelectStableRoutine(target));
    }

    private IEnumerator SelectStableRoutine(GameObject target)
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null || target == null)
            yield break;

        eventSystem.SetSelectedGameObject(null);

        yield return null;
        yield return new WaitForEndOfFrame();

        if (target == null || !target.activeInHierarchy)
            yield break;

        Selectable selectable = target.GetComponent<Selectable>();

        if (selectable == null || !selectable.IsInteractable())
            yield break;

        Canvas.ForceUpdateCanvases();

        eventSystem.SetSelectedGameObject(null);
        yield return null;

        eventSystem.SetSelectedGameObject(target);
        selectable.Select();
    }

    private void PlayReturnSfx()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayReturnSfx();
    }
}