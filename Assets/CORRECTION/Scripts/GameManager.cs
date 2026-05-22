using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject mainMenu;

    public enum GameState
    {
        Running,
        Pause
    }
    private GameState currentGameState = GameState.Running;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        UpdateGameState(currentGameState == GameState.Running ? GameState.Pause : GameState.Running);
    }

    void UpdateGameState(GameState newGameState)
    {
        var previousGameState = currentGameState;
        currentGameState = newGameState;
        switch (currentGameState)
        {
            case GameState.Running:
                mainMenu.SetActive(false);
                Cursor.lockState = CursorLockMode.Locked;
                break;
            case GameState.Pause:
                mainMenu.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                break;
            default:
                break;
        }
    }

    public void Restart()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}