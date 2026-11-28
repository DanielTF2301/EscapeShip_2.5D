using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Put it on an empty object in the MainMenu scene and hook the buttons to its public methods.
public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject optionsPanel;

    [Header("Info")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private TMP_Text maxLevelText;

    [Header("Locked credits")]
    [Tooltip("Added to the Credits button text until the last level has been completed.")]
    [SerializeField] private string lockedSuffix = " (locked)";

    string creditsOriginalText;

    void Start()
    {
        // Coming from the pause menu the game can be frozen.
        Time.timeScale = 1f;
        AudioListener.pause = false;

        ShowMain();

        bool canContinue = SaveSystem.GetMaxLevel() > 1 || SaveSystem.HasCheckpoint();
        if (continueButton != null)
        {
            continueButton.interactable = canContinue;
        }

        if (bestScoreText != null)
        {
            bestScoreText.text = "Best Score: " + SaveSystem.GetMaxScore();
        }

        if (maxLevelText != null)
        {
            maxLevelText.text = "Max Level: " + SaveSystem.GetMaxLevel();
        }

        UpdateCreditsButton();

#if UNITY_WEBGL
        // Application.Quit does nothing in a browser.
        if (quitButton != null)
        {
            quitButton.gameObject.SetActive(false);
        }
#endif
    }

    /// <summary>
    /// The Credits button is locked until the last level has been completed.
    /// </summary>
    void UpdateCreditsButton()
    {
        if (creditsButton == null) return;

        bool unlocked = SaveSystem.HasCompletedGame();
        creditsButton.interactable = unlocked;

        TMP_Text label = creditsButton.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            if (creditsOriginalText == null)
            {
                creditsOriginalText = label.text;
            }

            label.text = unlocked ? creditsOriginalText : creditsOriginalText + lockedSuffix;
            label.color = unlocked ? Color.white : new Color(1f, 1f, 1f, 0.4f);
        }
    }

    // Right-click the component title > Unlock Credits (test), with the game in Play mode.
    [ContextMenu("Unlock Credits (test)")]
    void UnlockCreditsForTesting()
    {
        SaveSystem.SetGameCompleted();
        UpdateCreditsButton();
    }

    public void NewGame()
    {
        SaveSystem.ClearCheckpoint();
        GameSession.ResetRun();
        LevelManager.LoadLevel(1);
    }

    public void Continue()
    {
        GameSession.ResetRun();
        LevelManager.LoadLevel(SaveSystem.GetMaxLevel());
    }

    public void ShowOptions()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void ShowMain()
    {
        optionsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void OpenCredits()
    {
        // Safety net: the button is already locked, but this keeps it locked if it is called from elsewhere.
        if (!SaveSystem.HasCompletedGame()) return;

        SceneManager.LoadScene(LevelManager.CreditsScene);
    }

    public void Quit()
    {
        Application.Quit();
    }
}