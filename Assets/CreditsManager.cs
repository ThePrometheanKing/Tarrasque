using UnityEngine;

public class CreditsManager : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float creditsDuration = 10f;

    private float timer;
    private bool isExiting;

    private void OnEnable()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    private void Update()
    {
        if (isExiting)
            return;

        timer += Time.unscaledDeltaTime;

        if (timer >= creditsDuration)
        {
            ExitCredits();
            return;
        }

        HandleSkipInput();
    }

    private void HandleSkipInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ExitCredits();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            ExitCredits();
            return;
        }

        if (UnityEngine.InputSystem.Gamepad.current != null &&
            UnityEngine.InputSystem.Gamepad.current.startButton.wasPressedThisFrame)
        {
            ExitCredits();
        }
    }

    private void ExitCredits()
    {
        if (isExiting)
            return;

        isExiting = true;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneTransition.TryPlayTransitionToMainMenu();
    }

    public void EndCredits()
    {
        ExitCredits();
    }
}