using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuUIHandler : MonoBehaviour
{
    public Button startButton;
    public Button exitButton;
    public TMP_InputField playerInput;
    public GameController controller;

    private void Start()
    {
        controller = FindFirstObjectByType<GameController>();

        if (controller == null)
        {
            Debug.LogError("GameController não encontrado na cena do menu.");
            return;
        }

        playerInput.text = controller.PlayerName;
    }

    private void OnEnable()
    {
        startButton.onClick.AddListener(OnStartClick);
        exitButton.onClick.AddListener(ExitButtonClick);
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveListener(OnStartClick);
        exitButton.onClick.RemoveListener(ExitButtonClick);
    }

    public void OnStartClick()
    {
        if (controller == null)
        {
            Debug.LogError("GameController está null");
            return;
        }

        if (playerInput == null)
        {
            Debug.LogError("playerInput está null");
            return;
        }

        controller.SetPlayerName(playerInput.text);
        SceneManager.LoadScene(2);
    }

    private void ExitButtonClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}