using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Kolosej.UI
{
    /// <summary>
    /// Glavni meni: Nova igra, Postavke, Izlaz i prikaz najboljeg rezultata.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] Button newGameButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button quitButton;
        [SerializeField] TMP_Text bestScoreText;
        [SerializeField] SettingsPanel settingsPanel;
        [SerializeField] LoadingScreen loadingScreen;
        [SerializeField] CanvasGroup mainGroup;

        void Awake()
        {
            newGameButton.onClick.AddListener(StartNewGame);
            settingsButton.onClick.AddListener(OpenSettings);
            quitButton.onClick.AddListener(Quit);
            settingsPanel.Closed += OnSettingsClosed;
        }

        void OnDestroy()
        {
            newGameButton.onClick.RemoveListener(StartNewGame);
            settingsButton.onClick.RemoveListener(OpenSettings);
            quitButton.onClick.RemoveListener(Quit);
            if (settingsPanel != null) settingsPanel.Closed -= OnSettingsClosed;
        }

        async void Start()
        {
            Time.timeScale = 1f;
            settingsPanel.gameObject.SetActive(false);
            Select(newGameButton);

            bestScoreText.text = "...";
            await Task.Delay(400); // pričekaj da se postavke učitaju
            bestScoreText.gameObject.SetActive(GameSettings.BestScore > 0);
            bestScoreText.text = GameSettings.BestScore.ToString("N0");
        }

        public void StartNewGame()
        {
            SetInteractable(false);
            loadingScreen.Load(SceneNames.Arena);
        }

        void OpenSettings()
        {
            SetInteractable(false);
            settingsPanel.Open();
        }

        void OnSettingsClosed()
        {
            SetInteractable(true);
            Select(settingsButton);
        }

        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void SetInteractable(bool value)
        {
            if (mainGroup != null) mainGroup.interactable = value;
        }

        static void Select(Selectable selectable)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(selectable.gameObject);
        }
    }
}
