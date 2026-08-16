using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages game progression across 1000 levels with exponential coin scaling
/// </summary>
public class ProgressionSystem : MonoBehaviour
{
    [System.Serializable]
    public class LevelData
    {
        public int levelNumber;
        public int targetScore;
        public int coinReward;
        public int movesAllowed;
        public float difficulty;
    }

    private Dictionary<int, LevelData> levels = new Dictionary<int, LevelData>();
    private int currentLevel = 1;
    private int totalCoinsEarned = 0;

    public static ProgressionSystem Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        InitializeLevels();
    }

    /// <summary>
    /// Initialize all 1000 levels with exponential coin scaling
    /// Formula: baseCoins * (1.015 ^ (level - 1))
    /// </summary>
    private void InitializeLevels()
    {
        const int baseCoins = 100;
        const float scaleFactor = 1.015f;
        const int totalLevels = 1000;

        for (int i = 1; i <= totalLevels; i++)
        {
            LevelData level = new LevelData
            {
                levelNumber = i,
                coinReward = CalculateCoinReward(i, baseCoins, scaleFactor),
                targetScore = CalculateTargetScore(i),
                movesAllowed = CalculateMovesAllowed(i),
                difficulty = CalculateDifficulty(i)
            };

            levels[i] = level;
        }

        Debug.Log($"✓ Progression system initialized with {totalLevels} levels");
    }

    /// <summary>
    /// Calculate coin reward with exponential scaling
    /// Prevents overflow with cap at 999,999 coins
    /// </summary>
    private int CalculateCoinReward(int levelNumber, float baseCoins, float scaleFactor)
    {
        float exponent = levelNumber - 1;
        float reward = baseCoins * Mathf.Pow(scaleFactor, exponent);
        return Mathf.Min((int)reward, 999999); // Cap at 999,999
    }

    /// <summary>
    /// Calculate target score based on level difficulty
    /// Early levels: 500 points per level
    /// Mid levels: 1000 points per level
    /// Late levels: 2000+ points per level
    /// </summary>
    private int CalculateTargetScore(int levelNumber)
    {
        if (levelNumber <= 100)
            return 500 + (levelNumber * 5);
        else if (levelNumber <= 500)
            return 1000 + ((levelNumber - 100) * 2);
        else
            return 2000 + ((levelNumber - 500) * 3);
    }

    /// <summary>
    /// Calculate allowed moves with strategic difficulty progression
    /// </summary>
    private int CalculateMovesAllowed(int levelNumber)
    {
        if (levelNumber <= 50)
            return 30 + (50 - levelNumber);  // 30-80 moves for levels 1-50
        else if (levelNumber <= 200)
            return 30;                        // 30 moves for levels 51-200
        else if (levelNumber <= 500)
            return 25;                        // 25 moves for levels 201-500
        else
            return 20;                        // 20 moves for levels 501-1000
    }

    /// <summary>
    /// Calculate difficulty rating (0.0 to 10.0)
    /// </summary>
    private float CalculateDifficulty(int levelNumber)
    {
        float progress = levelNumber / 1000f;
        return Mathf.Clamp01(progress * 10f);
    }

    public LevelData GetLevel(int levelNumber)
    {
        if (levels.ContainsKey(levelNumber))
            return levels[levelNumber];

        Debug.LogError($"Level {levelNumber} not found!");
        return null;
    }

    public void CompleteLevel(int levelNumber, int score)
    {
        if (score >= levels[levelNumber].targetScore)
        {
            totalCoinsEarned += levels[levelNumber].coinReward;
            currentLevel = Mathf.Min(levelNumber + 1, 1000);
            Debug.Log($"✓ Level {levelNumber} completed! Coins earned: {levels[levelNumber].coinReward}");
        }
    }

    public int GetCurrentLevel() => currentLevel;
    public int GetTotalCoinsEarned() => totalCoinsEarned;
    public int GetTotalLevels() => 1000;
    public float GetProgressPercentage() => (currentLevel / 1000f) * 100f;

    /// <summary>
    /// Get stats for a specific level
    /// </summary>
    public (int coins, int score, int moves, float difficulty) GetLevelStats(int levelNumber)
    {
        var level = GetLevel(levelNumber);
        if (level != null)
            return (level.coinReward, level.targetScore, level.movesAllowed, level.difficulty);
        return (0, 0, 0, 0);
    }

    /// <summary>
    /// Get cumulative stats up to a specific level
    /// </summary>
    public int GetCumulativeCoins(int upToLevel)
    {
        int total = 0;
        for (int i = 1; i <= Mathf.Min(upToLevel, 1000); i++)
        {
            total += levels[i].coinReward;
        }
        return total;
    }
}
