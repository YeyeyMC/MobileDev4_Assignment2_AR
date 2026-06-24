using System;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Game")] 
    [SerializeField] private float gameDuration = 60f;
    [SerializeField] private BasketballShooter shooter;
    [SerializeField] private ARHoopPlacer hoopPlacer;

    [Header("UI Panels")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject placementPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject resultsPanel;
    
    [Header("UI Text")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private TextMeshProUGUI finalStatsText;
    
    public GameState State { get; private set; }
    public int Score { get; private set; }
    public int Combo { get; private set; }
    public int BestCombo { get; private set; }
    public int MadeShots { get; private set; }
    public int CleanShots { get; private set; }
    public int MissedShots { get; private set; }

    private float timer;

    private void Update()
    {
        if (State != GameState.Playing) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = 0f;
            FinishGame();
        }

        RefreshUI();
    }
    
    public void StartPlacement()
    {
        ResetStats();
        
        if (hoopPlacer != null) hoopPlacer.ClearHoop();
        if (shooter != null) shooter.SetCanShoot(false);
        
        SetState(GameState.PlacingHoop);
        SetMessage("Scan the floor, then tap a plane to place the hoop");
    }

    public void OnHoopPlaced()
    {
        timer = gameDuration;
        
        if (shooter != null) shooter.SetCanShoot(true);
        
        SetState(GameState.Playing);
        SetMessage("Drag from the ball and release to shoot");
        
        RefreshUI();
    }

    public void RegisterScore(bool cleanShot)
    {
        if (State != GameState.Playing) return;

        MadeShots++;
        Combo++;
        BestCombo = Mathf.Max(BestCombo, Combo);

        int basePoints = cleanShot ? 3 : 2;
        int comboBonus = Combo >= 3 ? Combo - 2 : 0;
        Score += basePoints + comboBonus;

        if (cleanShot) CleanShots++;
        SetMessage(cleanShot ? $"Clean shot! +{basePoints + comboBonus}" : $"Basket! +{basePoints + comboBonus}");
        RefreshUI();
    }
    
    public void RegisterMiss()
    {
        if (State != GameState.Playing) return;
        
        MissedShots++;
        Combo = 0;
        SetMessage("Miss! Combo reset");
        RefreshUI();
    }

    public void FinishGame()
    {
        if (shooter != null) shooter.SetCanShoot(false);
        SetState(GameState.Results);

        if (finalStatsText != null)
        {
            finalStatsText.text = $"Score: {Score}\nMade shots: {MadeShots}\nClean shots: {CleanShots}\nMissed shots: {MissedShots}\nBest combo: x{BestCombo}";
        }
    }

    public void BackToMenu()
    {
        if (shooter != null) shooter.ClearBalls();
        if (hoopPlacer != null) hoopPlacer.ClearHoop();
        SetState(GameState.Menu);
    }

    private void ResetStats()
    {
        Score = 0;
        Combo = 0;
        BestCombo = 0;
        MadeShots = 0;
        CleanShots = 0;
        MissedShots = 0;
    }
    
    private void SetState(GameState newState)
    {
        State = newState;
        if (menuPanel != null) menuPanel.SetActive(newState == GameState.Menu);
        if (placementPanel != null) placementPanel.SetActive(newState == GameState.PlacingHoop);
        if (gamePanel != null) gamePanel.SetActive(newState == GameState.Playing);
        if (resultsPanel != null) resultsPanel.SetActive(newState == GameState.Results);
    }

    private void RefreshUI()
    {
        if (scoreText != null) scoreText.text = $"Score: {Score}";
        if (comboText != null) comboText.text = Combo > 1 ? $"Combo x{Combo}" : "Combo x0";
        if (timerText != null) timerText.text = $"Time: {Mathf.CeilToInt(timer)}";
    }

    private void SetMessage(string text)
    {
        if (messageText != null) messageText.text = text;
    }
}

public enum GameState
{
    Menu,
    PlacingHoop,
    Playing,
    Results
}
