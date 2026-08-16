using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Achievement
{
    public string id;
    public string name;
    public string description;
    public float progressPercentage;
    public bool isUnlocked;
    public int rewardCoins;
    public int rewardGems;
    public AchievementType type;
    public float targetValue;
    public DateTime unlockedDate;
}

public enum AchievementType
{
    MergeCount,
    CoinEarned,
    LevelReached,
    ItemChainCollected,
    SpeedRun,
    ConsecutiveMerges,
    EventsCompleted,
    BundlesPurchased,
    GemsAccumulated,
    MaxLevelReached,
    PlaySessionMinutes,
    UniqueItemsCollected
}

[Serializable]
public class AchievementProgress
{
    public string achievementId;
    public float currentProgress;
    public bool claimed;
}

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    [SerializeField] private List<Achievement> achievements = new List<Achievement>();
    private Dictionary<string, AchievementProgress> progressData = new Dictionary<string, AchievementProgress>();
    private List<string> recentUnlocks = new List<string>();

    public delegate void AchievementUnlockedDelegate(Achievement achievement);
    public event AchievementUnlockedDelegate OnAchievementUnlocked;

    private const string ACHIEVEMENT_SAVE_KEY = "MM_AchievementData";
    private const string PROGRESS_SAVE_KEY = "MM_AchievementProgress";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Debug.Log("[AchievementManager] Initialized singleton instance");
        InitializeAchievements();
        LoadAchievementData();
    }

    private void InitializeAchievements()
    {
        Debug.Log("[AchievementManager] Initializing achievement definitions");

        achievements.Clear();

        achievements.Add(new Achievement
        {
            id = "merging_master",
            name = "Merging Master",
            description = "Complete 100 merges",
            type = AchievementType.MergeCount,
            targetValue = 100f,
            rewardCoins = 5000,
            rewardGems = 50
        });

        achievements.Add(new Achievement
        {
            id = "coin_collector",
            name = "Coin Collector",
            description = "Earn 100,000 coins",
            type = AchievementType.CoinEarned,
            targetValue = 100000f,
            rewardCoins = 10000,
            rewardGems = 100
        });

        achievements.Add(new Achievement
        {
            id = "level_climber",
            name = "Level Climber",
            description = "Reach level 100",
            type = AchievementType.LevelReached,
            targetValue = 100f,
            rewardCoins = 7500,
            rewardGems = 75
        });

        achievements.Add(new Achievement
        {
            id = "item_chain_collector",
            name = "Item Chain Collector",
            description = "Collect 10 different item chains",
            type = AchievementType.ItemChainCollected,
            targetValue = 10f,
            rewardCoins = 6000,
            rewardGems = 60
        });

        achievements.Add(new Achievement
        {
            id = "speed_demon",
            name = "Speed Demon",
            description = "Complete a level in under 30 seconds",
            type = AchievementType.SpeedRun,
            targetValue = 1f,
            rewardCoins = 3000,
            rewardGems = 30
        });

        achievements.Add(new Achievement
        {
            id = "perfect_merge",
            name = "Perfect Merge",
            description = "Complete 10 consecutive merges without failure",
            type = AchievementType.ConsecutiveMerges,
            targetValue = 10f,
            rewardCoins = 4000,
            rewardGems = 40
        });

        achievements.Add(new Achievement
        {
            id = "event_champion",
            name = "Event Champion",
            description = "Complete 5 events",
            type = AchievementType.EventsCompleted,
            targetValue = 5f,
            rewardCoins = 8000,
            rewardGems = 80
        });

        achievements.Add(new Achievement
        {
            id = "economy_expert",
            name = "Economy Expert",
            description = "Purchase 20 bundles",
            type = AchievementType.BundlesPurchased,
            targetValue = 20f,
            rewardCoins = 2000,
            rewardGems = 20
        });

        achievements.Add(new Achievement
        {
            id = "gem_hoarder",
            name = "Gem Hoarder",
            description = "Accumulate 500 gems",
            type = AchievementType.GemsAccumulated,
            targetValue = 500f,
            rewardCoins = 9000,
            rewardGems = 150
        });

        achievements.Add(new Achievement
        {
            id = "grandmaster",
            name = "Grandmaster",
            description = "Reach level 500",
            type = AchievementType.MaxLevelReached,
            targetValue = 500f,
            rewardCoins = 25000,
            rewardGems = 250
        });

        achievements.Add(new Achievement
        {
            id = "endurance_runner",
            name = "Endurance Runner",
            description = "Play for 600+ minutes",
            type = AchievementType.PlaySessionMinutes,
            targetValue = 600f,
            rewardCoins = 12000,
            rewardGems = 120
        });

        achievements.Add(new Achievement
        {
            id = "collectors_pride",
            name = "Collector's Pride",
            description = "Collect 50 unique items",
            type = AchievementType.UniqueItemsCollected,
            targetValue = 50f,
            rewardCoins = 11000,
            rewardGems = 110
        });

        Debug.Log($"[AchievementManager] Initialized {achievements.Count} achievements");
    }

    public void UpdateProgress(AchievementType type, float value)
    {
        Debug.Log($"[AchievementManager] Updating progress for type {type}: +{value}");

        foreach (var achievement in achievements)
        {
            if (achievement.type != type || achievement.isUnlocked)
                continue;

            if (!progressData.ContainsKey(achievement.id))
            {
                progressData[achievement.id] = new AchievementProgress
                {
                    achievementId = achievement.id,
                    currentProgress = 0f,
                    claimed = false
                };
            }

            var progress = progressData[achievement.id];
            progress.currentProgress += value;

            achievement.progressPercentage = Mathf.Min(100f,
                (progress.currentProgress / achievement.targetValue) * 100f);

            Debug.Log($"[AchievementManager] {achievement.name} progress: {achievement.progressPercentage:F1}%");

            if (progress.currentProgress >= achievement.targetValue && !achievement.isUnlocked)
            {
                UnlockAchievement(achievement);
            }
        }

        SaveProgressData();
    }

    private void UnlockAchievement(Achievement achievement)
    {
        achievement.isUnlocked = true;
        achievement.unlockedDate = DateTime.Now;
        achievement.progressPercentage = 100f;

        Debug.Log($"[AchievementManager] ACHIEVEMENT UNLOCKED: {achievement.name}!");
        Debug.Log($"[AchievementManager] Rewards: {achievement.rewardCoins} coins, {achievement.rewardGems} gems");

        recentUnlocks.Add(achievement.id);
        OnAchievementUnlocked?.Invoke(achievement);

        SaveAchievementData();
    }

    public void ClaimReward(string achievementId)
    {
        var achievement = achievements.Find(a => a.id == achievementId);
        if (achievement != null && achievement.isUnlocked)
        {
            if (progressData.ContainsKey(achievementId))
            {
                progressData[achievementId].claimed = true;
            }
            Debug.Log($"[AchievementManager] Reward claimed for {achievement.name}");
            SaveProgressData();
        }
    }

    public List<Achievement> GetAllAchievements()
    {
        return new List<Achievement>(achievements);
    }

    public Achievement GetAchievementById(string id)
    {
        return achievements.Find(a => a.id == id);
    }

    public float GetCompletionPercentage()
    {
        if (achievements.Count == 0) return 0f;
        int unlockedCount = achievements.FindAll(a => a.isUnlocked).Count;
        return (unlockedCount / (float)achievements.Count) * 100f;
    }

    public int GetTotalRewardCoins()
    {
        int total = 0;
        foreach (var achievement in achievements)
        {
            if (achievement.isUnlocked && progressData.ContainsKey(achievement.id) && progressData[achievement.id].claimed)
            {
                total += achievement.rewardCoins;
            }
        }
        return total;
    }

    public int GetTotalRewardGems()
    {
        int total = 0;
        foreach (var achievement in achievements)
        {
            if (achievement.isUnlocked && progressData.ContainsKey(achievement.id) && progressData[achievement.id].claimed)
            {
                total += achievement.rewardGems;
            }
        }
        return total;
    }

    public List<string> GetRecentUnlocks()
    {
        return new List<string>(recentUnlocks);
    }

    public void ReportToLeaderboard(string playerName, int score)
    {
        Debug.Log($"[AchievementManager] Leaderboard hook: {playerName} - Completion: {GetCompletionPercentage():F1}% - Score: {score}");
    }

    private void SaveAchievementData()
    {
        try
        {
            string json = JsonUtility.ToJson(new AchievementList { achievements = achievements });
            PlayerPrefs.SetString(ACHIEVEMENT_SAVE_KEY, json);
            PlayerPrefs.Save();
            Debug.Log("[AchievementManager] Achievement data saved to PlayerPrefs");
        }
        catch (Exception e)
        {
            Debug.LogError($"[AchievementManager] Failed to save achievement data: {e.Message}");
        }
    }

    private void SaveProgressData()
    {
        try
        {
            List<AchievementProgress> progressList = new List<AchievementProgress>(progressData.Values);
            string json = JsonUtility.ToJson(new ProgressList { progressData = progressList });
            PlayerPrefs.SetString(PROGRESS_SAVE_KEY, json);
            PlayerPrefs.Save();
            Debug.Log("[AchievementManager] Progress data saved to PlayerPrefs");
        }
        catch (Exception e)
        {
            Debug.LogError($"[AchievementManager] Failed to save progress data: {e.Message}");
        }
    }

    private void LoadAchievementData()
    {
        try
        {
            if (PlayerPrefs.HasKey(ACHIEVEMENT_SAVE_KEY))
            {
                string json = PlayerPrefs.GetString(ACHIEVEMENT_SAVE_KEY);
                var loadedData = JsonUtility.FromJson<AchievementList>(json);
                if (loadedData?.achievements != null)
                {
                    achievements = loadedData.achievements;
                    Debug.Log($"[AchievementManager] Loaded {achievements.Count} achievements from PlayerPrefs");
                }
            }

            if (PlayerPrefs.HasKey(PROGRESS_SAVE_KEY))
            {
                string json = PlayerPrefs.GetString(PROGRESS_SAVE_KEY);
                var loadedProgress = JsonUtility.FromJson<ProgressList>(json);
                if (loadedProgress?.progressData != null)
                {
                    progressData.Clear();
                    foreach (var prog in loadedProgress.progressData)
                    {
                        progressData[prog.achievementId] = prog;
                    }
                    Debug.Log($"[AchievementManager] Loaded progress for {progressData.Count} achievements");
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[AchievementManager] Failed to load achievement data: {e.Message}");
            Debug.Log("[AchievementManager] Using default achievement definitions");
        }
    }

    [Serializable]
    private class AchievementList
    {
        public List<Achievement> achievements = new List<Achievement>();
    }

    [Serializable]
    private class ProgressList
    {
        public List<AchievementProgress> progressData = new List<AchievementProgress>();
    }
}
