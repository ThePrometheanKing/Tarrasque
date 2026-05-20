using UnityEngine;
using UnityEngine.SceneManagement;

public class GameDebug : MonoBehaviour
{
    public static bool AllowSinglePlayerStart { get; private set; }

    [Header("Debug")]
    [SerializeField] private bool allowSinglePlayerStart;
    [SerializeField] private bool enableDebugShortcuts = true;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        AllowSinglePlayerStart = allowSinglePlayerStart;
    }

    private void Update()
    {
        if (!enableDebugShortcuts)
            return;

        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            if (!SceneTransition.TryPlayTransitionToCredits())
                SceneManager.LoadScene("Credits");
        }
    }

    private void OnValidate()
    {
        AllowSinglePlayerStart = allowSinglePlayerStart;
    }
}