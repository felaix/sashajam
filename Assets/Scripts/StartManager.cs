using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button settingsButton;

    [SerializeField] private GameObject settings;

    private void Awake()
    {
        startButton.onClick.AddListener(() => StartGame());
        quitButton.onClick.AddListener(() => QuitGame());
        settingsButton.onClick.AddListener(() => OpenSettings());
    }

    private void OpenSettings()
    {
        settings.gameObject.SetActive(true);
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void StartGame()
    {
        SceneManager.LoadScene(1);
    }
}
