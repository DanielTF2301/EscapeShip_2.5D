using UnityEngine;

// One per level scene. Keeps the score of the current attempt, shows it on screen
// and saves the best score and the highest level reached.
// Dying loses the points of the current attempt; completing the level banks them.
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private int levelCompleteBonus = 100;

    bool completed;

    /// <summary>
    /// Points earned in the current attempt of this level.
    /// </summary>
    public int LevelScore { get; private set; }

    /// <summary>
    /// Points banked from previous levels plus the current attempt.
    /// </summary>
    public int TotalScore => GameSession.TotalScore + LevelScore;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    void Start()
    {
        // Remember the highest level reached.
        int level = LevelManager.CurrentLevelNumber();
        if (level > 0)
        {
            SaveSystem.SaveMaxLevel(level);
        }
    }

    public void AddScore(int points)
    {
        if (completed) return;
        LevelScore += points;
    }

    /// <summary>
    /// Call when the level is finished: adds the bonus, banks the points and saves the best score.
    /// </summary>
    public void CompleteLevel()
    {
        if (completed) return;
        completed = true;

        LevelScore += levelCompleteBonus;
        GameSession.Bank(LevelScore);
        LevelScore = 0;

        SaveSystem.SaveMaxScore(GameSession.TotalScore);

        // Finishing the last level unlocks the credits.
        if (LevelManager.CurrentLevelNumber() == LevelManager.LevelCount)
        {
            SaveSystem.SetGameCompleted();
        }
    }

    /// <summary>
    /// Call when the ship dies: the best score is saved with what was earned so far.
    /// </summary>
    public void RegisterDeath()
    {
        SaveSystem.SaveMaxScore(TotalScore);
    }

    /// <summary>
    /// Best score saved, or the current total if it is already higher. Used by the HUD.
    /// </summary>
    public int BestScore => Mathf.Max(SaveSystem.GetMaxScore(), TotalScore);

    // Right-click the component title > Reset Save Data (handy while testing).
    [ContextMenu("Reset Save Data")]
    void ResetSaveData()
    {
        SaveSystem.ClearAll();
        GameSession.ResetRun();
        Debug.Log("Save data reset");
    }
}