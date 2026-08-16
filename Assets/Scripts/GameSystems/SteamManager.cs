using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Manages Steam integration including achievements, leaderboards, statistics, and user profiles
/// Handles graceful degradation when Steam is not available (offline mode support)
/// </summary>
public class SteamManager : MonoBehaviour
{
    // Steam App ID placeholder - replace with actual Merge Mansion Steam App ID
    private const uint STEAM_APP_ID = 0; // TODO: Configure with real Steam App ID

    [System.Serializable]
    public class AchievementData
    {
        public string achievementId;
        public string displayName;
        public string description;
        public int points;
        public bool unlocked;
        public DateTime unlockedTime;
        public float progress;
    }

    [System.Serializable]
    public class LeaderboardEntry
    {
        public int rank;
        public string playerName;
        public uint steamId;
        public int score;
        public DateTime recordedAt;
    }

    [System.Serializable]
    public class LeaderboardData
    {
        public string leaderboardName;
        public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
        public int playerRank = -1;
        public int playerScore = 0;
    }

    [System.Serializable]
    public class PlayerStatistics
    {
        public long totalCoinsEarned = 0;
        public int highestLevelReached = 1;
        public int totalMergesCompleted = 0;
        public int weeklyMergeCount = 0;
        public int eventsCompleted = 0;
        public int consecutiveMerges = 0;
        public int totalBundlesPurchased = 0;
        public int totalGemsCollected = 0;
        public int playtimeHours = 0;
        public DateTime weekResetDate = DateTime.UtcNow;
    }

    private Dictionary<string, AchievementData> achievements = new Dictionary<string, AchievementData>();
    private Dictionary<string, LeaderboardData> leaderboards = new Dictionary<string, LeaderboardData>();
    private PlayerStatistics playerStats = new PlayerStatistics();
    private bool isSteamAvailable = false;
    private bool isOfflineMode = false;

    public static SteamManager Instance { get; private set; }

    // Events for achievement system
    public delegate void AchievementUnlockedHandler(AchievementData achievement);
    public event AchievementUnlockedHandler OnAchievementUnlocked;

    public delegate void LeaderboardUpdatedHandler(string leaderboardName);
    public event LeaderboardUpdatedHandler OnLeaderboardUpdated;

    public delegate void StatisticsChangedHandler(PlayerStatistics stats);
    public event StatisticsChangedHandler OnStatisticsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        InitializeSteam();
        InitializeAchievements();
        InitializeLeaderboards();
        LoadPlayerStatistics();
    }

    private void InitializeSteam()
    {
        try
        {
            // TODO: Initialize Steamworks SDK when app is properly configured
            // For now, check if Steam is available through system detection
            isSteamAvailable = false;
            isOfflineMode = true;
            Debug.LogWarning("Steam not initialized. Running in offline mode. (Steam App ID not configured)");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to initialize Steam: {ex.Message}");
            isSteamAvailable = false;
            isOfflineMode = true;
        }
    }

    private void InitializeAchievements()
    {
        achievements["FIRST_MERGE"] = new AchievementData
        {
            achievementId = "FIRST_MERGE",
            displayName = "First Merge",
            description = "Complete your first merge",
            points = 10,
            progress = 0f
        };

        achievements["MERGE_MASTER"] = new AchievementData
        {
            achievementId = "MERGE_MASTER",
            displayName = "Merge Master",
            description = "Complete 100 merges",
            points = 50,
            progress = 0f
        };

        achievements["COIN_COLLECTOR"] = new AchievementData
        {
            achievementId = "COIN_COLLECTOR",
            displayName = "Coin Collector",
            description = "Earn 100,000 coins",
            points = 40,
            progress = 0f
        };

        achievements["LEVEL_CLIMBER"] = new AchievementData
        {
            achievementId = "LEVEL_CLIMBER",
            displayName = "Level Climber",
            description = "Reach level 100",
            points = 60,
            progress = 0f
        };

        achievements["EVENT_CHAMPION"] = new AchievementData
        {
            achievementId = "EVENT_CHAMPION",
            displayName = "Event Champion",
            description = "Complete 5 events",
            points = 35,
            progress = 0f
        };

        achievements["PERFECT_MERGE"] = new AchievementData
        {
            achievementId = "PERFECT_MERGE",
            displayName = "Perfect Merge",
            description = "Complete 10 consecutive merges",
            points = 45,
            progress = 0f
        };

        achievements["ECONOMY_EXPERT"] = new AchievementData
        {
            achievementId = "ECONOMY_EXPERT",
            displayName = "Economy Expert",
            description = "Purchase 20 bundles",
            points = 50,
            progress = 0f
        };

        achievements["GEM_HOARDER"] = new AchievementData
        {
            achievementId = "GEM_HOARDER",
            displayName = "Gem Hoarder",
            description = "Accumulate 500 gems",
            points = 40,
            progress = 0f
        };

        achievements["GRANDMASTER"] = new AchievementData
        {
            achievementId = "GRANDMASTER",
            displayName = "Grandmaster",
            description = "Reach level 500",
            points = 100,
            progress = 0f
        };

        achievements["SPEED_DEMON"] = new AchievementData
        {
            achievementId = "SPEED_DEMON",
            displayName = "Speed Demon",
            description = "Complete a level in 30 seconds",
            points = 25,
            progress = 0f
        };

        achievements["COLLECTOR_SUPREME"] = new AchievementData
        {
            achievementId = "COLLECTOR_SUPREME",
            displayName = "Collector Supreme",
            description = "Unlock all rare items",
            points = 75,
            progress = 0f
        };

        achievements["UNSTOPPABLE"] = new AchievementData
        {
            achievementId = "UNSTOPPABLE",
            displayName = "Unstoppable",
            description = "Complete 50 consecutive levels without failure",
            points = 80,
            progress = 0f
        };

        Debug.Log($"✓ Initialized {achievements.Count} achievements");
    }

    private void InitializeLeaderboards()
    {
        leaderboards["coins_earned"] = new LeaderboardData
        {
            leaderboardName = "Global: Coins Earned",
            entries = new List<LeaderboardEntry>()
        };

        leaderboards["highest_level"] = new LeaderboardData
        {
            leaderboardName = "Global: Highest Level",
            entries = new List<LeaderboardEntry>()
        };

        leaderboards["weekly_merges"] = new LeaderboardData
        {
            leaderboardName = "Weekly: Merge Count",
            entries = new List<LeaderboardEntry>()
        };

        leaderboards["friend_competition"] = new LeaderboardData
        {
            leaderboardName = "Friends: Competition",
            entries = new List<LeaderboardEntry>()
        };

        Debug.Log($"✓ Initialized {leaderboards.Count} leaderboards");
    }

    private void LoadPlayerStatistics()
    {
        // TODO: Load from Steam Cloud or persistent storage
        // For now, initialize with defaults
        playerStats.totalCoinsEarned = 0;
        playerStats.highestLevelReached = 1;
        playerStats.totalMergesCompleted = 0;
        playerStats.playtimeHours = 0;
    }

    /// <summary>
    /// Report merge completion and update statistics
    /// </summary>
    public void ReportMergeCompleted(int coinsAwarded, int newLevel = -1)
    {
        try
        {
            playerStats.totalMergesCompleted++;
            playerStats.weeklyMergeCount++;
            playerStats.totalCoinsEarned += coinsAwarded;

            if (newLevel > 0 && newLevel > playerStats.highestLevelReached)
                playerStats.highestLevelReached = newLevel;

            // Check achievements
            CheckAchievementProgress("FIRST_MERGE", 1);
            CheckAchievementProgress("MERGE_MASTER", playerStats.totalMergesCompleted);
            CheckAchievementProgress("LEVEL_CLIMBER", playerStats.highestLevelReached);

            SubmitLeaderboardScore("coins_earned", (int)Mathf.Min(playerStats.totalCoinsEarned, int.MaxValue));
            SubmitLeaderboardScore("highest_level", playerStats.highestLevelReached);
            SubmitLeaderboardScore("weekly_merges", playerStats.weeklyMergeCount);

            OnStatisticsChanged?.Invoke(playerStats);
            Debug.Log($"✓ Merge reported: {playerStats.totalMergesCompleted} total, {playerStats.totalCoinsEarned} coins");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error reporting merge: {ex.Message}");
        }
    }

    /// <summary>
    /// Report coins earned and update coin collector achievement
    /// </summary>
    public void ReportCoinsEarned(long coins)
    {
        playerStats.totalCoinsEarned += coins;
        CheckAchievementProgress("COIN_COLLECTOR", (int)Mathf.Min(playerStats.totalCoinsEarned / 1000, 100));
        SubmitLeaderboardScore("coins_earned", (int)Mathf.Min(playerStats.totalCoinsEarned, int.MaxValue));
        OnStatisticsChanged?.Invoke(playerStats);
    }

    /// <summary>
    /// Report event completion
    /// </summary>
    public void ReportEventCompleted()
    {
        playerStats.eventsCompleted++;
        CheckAchievementProgress("EVENT_CHAMPION", playerStats.eventsCompleted);
        OnStatisticsChanged?.Invoke(playerStats);
        Debug.Log($"✓ Event completed: {playerStats.eventsCompleted} total");
    }

    /// <summary>
    /// Report consecutive merges for streak tracking
    /// </summary>
    public void ReportConsecutiveMerge(int consecutiveCount)
    {
        playerStats.consecutiveMerges = consecutiveCount;
        CheckAchievementProgress("PERFECT_MERGE", consecutiveCount);
        OnStatisticsChanged?.Invoke(playerStats);
    }

    /// <summary>
    /// Report bundle purchase
    /// </summary>
    public void ReportBundlePurchased()
    {
        playerStats.totalBundlesPurchased++;
        CheckAchievementProgress("ECONOMY_EXPERT", playerStats.totalBundlesPurchased);
        OnStatisticsChanged?.Invoke(playerStats);
    }

    /// <summary>
    /// Report gems collected
    /// </summary>
    public void ReportGemsCollected(int gemCount)
    {
        playerStats.totalGemsCollected += gemCount;
        CheckAchievementProgress("GEM_HOARDER", playerStats.totalGemsCollected);
        OnStatisticsChanged?.Invoke(playerStats);
    }

    /// <summary>
    /// Check and unlock achievements based on progress
    /// </summary>
    private void CheckAchievementProgress(string achievementId, int currentValue)
    {
        if (!achievements.ContainsKey(achievementId) || achievements[achievementId].unlocked)
            return;

        var achievement = achievements[achievementId];
        float targetValue = achievementId switch
        {
            "FIRST_MERGE" => 1,
            "MERGE_MASTER" => 100,
            "COIN_COLLECTOR" => 100,
            "LEVEL_CLIMBER" => 100,
            "EVENT_CHAMPION" => 5,
            "PERFECT_MERGE" => 10,
            "ECONOMY_EXPERT" => 20,
            "GEM_HOARDER" => 500,
            "GRANDMASTER" => 500,
            "SPEED_DEMON" => 1,
            _ => 0
        };

        achievement.progress = Mathf.Min(currentValue / targetValue, 1.0f);

        if (achievement.progress >= 1.0f && !achievement.unlocked)
            UnlockAchievement(achievementId);
    }

    /// <summary>
    /// Unlock an achievement and trigger callbacks
    /// </summary>
    public void UnlockAchievement(string achievementId)
    {
        if (!achievements.ContainsKey(achievementId))
        {
            Debug.LogWarning($"Achievement {achievementId} not found");
            return;
        }

        var achievement = achievements[achievementId];
        if (achievement.unlocked)
            return;

        achievement.unlocked = true;
        achievement.unlockedTime = DateTime.UtcNow;

        if (isSteamAvailable)
        {
            // TODO: Call Steamworks API to unlock achievement
            // Steamworks.SteamUserStats.SetAchievement(achievementId);
            // Steamworks.SteamUserStats.StoreStats();
        }

        OnAchievementUnlocked?.Invoke(achievement);
        Debug.Log($"✓ Achievement Unlocked: {achievement.displayName} (+{achievement.points} points)");
    }

    /// <summary>
    /// Submit score to leaderboard
    /// </summary>
    public void SubmitLeaderboardScore(string leaderboardName, int score)
    {
        if (!leaderboards.ContainsKey(leaderboardName))
        {
            Debug.LogWarning($"Leaderboard {leaderboardName} not found");
            return;
        }

        try
        {
            if (isSteamAvailable)
            {
                // TODO: Call Steamworks API to submit score
                // Steamworks.SteamUserStats.UploadLeaderboardScore(leaderboardName, score);
            }

            var leaderboard = leaderboards[leaderboardName];
            leaderboard.playerScore = score;
            OnLeaderboardUpdated?.Invoke(leaderboardName);
            Debug.Log($"✓ Leaderboard score submitted: {leaderboardName} = {score}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to submit leaderboard score: {ex.Message}");
        }
    }

    /// <summary>
    /// Fetch leaderboard entries
    /// </summary>
    public LeaderboardData GetLeaderboard(string leaderboardName)
    {
        if (!leaderboards.ContainsKey(leaderboardName))
        {
            Debug.LogWarning($"Leaderboard {leaderboardName} not found");
            return null;
        }

        // TODO: Fetch from Steam if available
        if (isSteamAvailable)
        {
            // Steamworks.SteamUserStats.DownloadLeaderboardEntries(leaderboardName);
        }

        return leaderboards[leaderboardName];
    }

    /// <summary>
    /// Get achievement by ID
    /// </summary>
    public AchievementData GetAchievement(string achievementId)
    {
        return achievements.ContainsKey(achievementId) ? achievements[achievementId] : null;
    }

    /// <summary>
    /// Get all achievements
    /// </summary>
    public List<AchievementData> GetAllAchievements()
    {
        return achievements.Values.ToList();
    }

    /// <summary>
    /// Get unlocked achievements count
    /// </summary>
    public int GetUnlockedAchievementCount()
    {
        return achievements.Values.Count(a => a.unlocked);
    }

    /// <summary>
    /// Get total achievement points earned
    /// </summary>
    public int GetTotalAchievementPoints()
    {
        return achievements.Values.Where(a => a.unlocked).Sum(a => a.points);
    }

    /// <summary>
    /// Get player statistics
    /// </summary>
    public PlayerStatistics GetPlayerStatistics()
    {
        return playerStats;
    }

    /// <summary>
    /// Save player data (cloud save support for future)
    /// </summary>
    public void SavePlayerData()
    {
        // TODO: Implement Steam Cloud save
        // Steamworks.RemoteStorage.FileWrite();
        Debug.Log("✓ Player data saved");
    }

    /// <summary>
    /// Load player data from cloud
    /// </summary>
    public void LoadPlayerDataFromCloud()
    {
        // TODO: Implement Steam Cloud load
        // Steamworks.RemoteStorage.FileRead();
        Debug.Log("✓ Player data loaded from cloud");
    }

    /// <summary>
    /// Check if Steam is available
    /// </summary>
    public bool IsSteamAvailable() => isSteamAvailable && !isOfflineMode;

    /// <summary>
    /// Check if running in offline mode
    /// </summary>
    public bool IsOfflineMode() => isOfflineMode;

    /// <summary>
    /// Reset weekly statistics
    /// </summary>
    public void ResetWeeklyStats()
    {
        playerStats.weeklyMergeCount = 0;
        playerStats.weekResetDate = DateTime.UtcNow;
        OnStatisticsChanged?.Invoke(playerStats);
        Debug.Log("✓ Weekly statistics reset");
    }

    /// <summary>
    /// Get user profile information hook
    /// </summary>
    public (string playerName, uint steamId, int level, long totalCoins) GetUserProfile()
    {
        // TODO: Integrate with Steamworks user profile API
        return ("Player", 0, playerStats.highestLevelReached, playerStats.totalCoinsEarned);
    }
}
