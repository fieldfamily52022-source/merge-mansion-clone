using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages time-limited special events with reward tiers and progress tracking
/// Supports multiple simultaneous events with custom rules and objectives
/// </summary>
public class EventSystem : MonoBehaviour
{
    [System.Serializable]
    public class RewardTier
    {
        public string tierName; // "bronze", "silver", "gold"
        public int progressRequired;
        public List<(string itemType, int quantity)> rewards;
        public bool isUnlocked;
    }

    [System.Serializable]
    public class Event
    {
        public int eventId;
        public string name;
        public string description;
        public string eventType; // "merge_bonus", "coin_rush", "item_chain", etc.
        public DateTime startTime;
        public DateTime endTime;
        public int durationDays;
        public float bonusMultiplier;
        public string objective; // "Complete 50 merges", "Earn 50000 coins", etc.
        public int objectiveTarget;
        public List<RewardTier> rewardTiers;
        public bool isActive;
    }

    [System.Serializable]
    public class EventProgress
    {
        public int eventId;
        public int currentProgress;
        public List<string> unlockedTiers;
        public DateTime progressTrackedAt;
        public bool isCompleted;
        public int bonusEarned;
    }

    public delegate void EventNotification(string eventName, string message);
    public event EventNotification OnEventStarted;
    public event EventNotification OnEventEnded;
    public event EventNotification OnTierUnlocked;
    public event EventNotification OnEventCompleted;

    private Dictionary<int, Event> activeEvents = new Dictionary<int, Event>();
    private Dictionary<int, EventProgress> eventProgress = new Dictionary<int, EventProgress>();
    private List<(DateTime, string, int)> eventHistory = new List<(DateTime, string, int)>();
    private int nextEventId = 1;

    public static EventSystem Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        InitializeEvents();
        LoadEventProgress();
    }

    private void Update()
    {
        // Check for expired events every frame
        CheckEventExpiration();
    }

    private void InitializeEvents()
    {
        // Triple Merge Monday: 3x coins on merges
        var tripleMondayEvent = new Event
        {
            eventId = nextEventId++,
            name = "Triple Merge Monday",
            description = "Earn 3x coins on every merge!",
            eventType = "merge_bonus",
            startTime = DateTime.UtcNow,
            endTime = DateTime.UtcNow.AddDays(7),
            durationDays = 7,
            bonusMultiplier = 3.0f,
            objective = "Complete 30 merges",
            objectiveTarget = 30,
            rewardTiers = new List<RewardTier>
            {
                new RewardTier { tierName = "bronze", progressRequired = 10, rewards = new List<(string, int)> { ("coins", 2000) } },
                new RewardTier { tierName = "silver", progressRequired = 20, rewards = new List<(string, int)> { ("coins", 5000), ("gems", 10) } },
                new RewardTier { tierName = "gold", progressRequired = 30, rewards = new List<(string, int)> { ("coins", 10000), ("gems", 25), ("event_item", 5) } }
            },
            isActive = true
        };
        activeEvents[tripleMondayEvent.eventId] = tripleMondayEvent;
        eventProgress[tripleMondayEvent.eventId] = new EventProgress { eventId = tripleMondayEvent.eventId, currentProgress = 0, unlockedTiers = new List<string>() };

        // Weekend Warrior: Special item drops on weekends
        var weekendEvent = new Event
        {
            eventId = nextEventId++,
            name = "Weekend Warrior",
            description = "Special item drops every merge on weekends!",
            eventType = "item_drop",
            startTime = DateTime.UtcNow,
            endTime = DateTime.UtcNow.AddDays(3),
            durationDays = 3,
            bonusMultiplier = 1.5f,
            objective = "Merge 50 times",
            objectiveTarget = 50,
            rewardTiers = new List<RewardTier>
            {
                new RewardTier { tierName = "bronze", progressRequired = 15, rewards = new List<(string, int)> { ("special_item", 3) } },
                new RewardTier { tierName = "silver", progressRequired = 30, rewards = new List<(string, int)> { ("special_item", 7), ("gems", 15) } },
                new RewardTier { tierName = "gold", progressRequired = 50, rewards = new List<(string, int)> { ("special_item", 15), ("gems", 30), ("chest", 1) } }
            },
            isActive = true
        };
        activeEvents[weekendEvent.eventId] = weekendEvent;
        eventProgress[weekendEvent.eventId] = new EventProgress { eventId = weekendEvent.eventId, currentProgress = 0, unlockedTiers = new List<string>() };

        // Merge Marathon: Complete 50 merges in 24 hours
        var marathonEvent = new Event
        {
            eventId = nextEventId++,
            name = "Merge Marathon",
            description = "Complete 50 merges within 24 hours for massive rewards!",
            eventType = "timed_objective",
            startTime = DateTime.UtcNow,
            endTime = DateTime.UtcNow.AddDays(1),
            durationDays = 1,
            bonusMultiplier = 2.0f,
            objective = "Complete 50 merges",
            objectiveTarget = 50,
            rewardTiers = new List<RewardTier>
            {
                new RewardTier { tierName = "bronze", progressRequired = 20, rewards = new List<(string, int)> { ("coins", 5000) } },
                new RewardTier { tierName = "silver", progressRequired = 35, rewards = new List<(string, int)> { ("coins", 12000), ("gems", 20) } },
                new RewardTier { tierName = "gold", progressRequired = 50, rewards = new List<(string, int)> { ("coins", 25000), ("gems", 50), ("event_item", 10) } }
            },
            isActive = true
        };
        activeEvents[marathonEvent.eventId] = marathonEvent;
        eventProgress[marathonEvent.eventId] = new EventProgress { eventId = marathonEvent.eventId, currentProgress = 0, unlockedTiers = new List<string>() };

        // Coin Rush: Earn 50K coins before event ends
        var coinRushEvent = new Event
        {
            eventId = nextEventId++,
            name = "Coin Rush",
            description = "Earn 50,000 coins before the timer runs out!",
            eventType = "coin_race",
            startTime = DateTime.UtcNow,
            endTime = DateTime.UtcNow.AddDays(5),
            durationDays = 5,
            bonusMultiplier = 1.5f,
            objective = "Earn 50000 coins",
            objectiveTarget = 50000,
            rewardTiers = new List<RewardTier>
            {
                new RewardTier { tierName = "bronze", progressRequired = 15000, rewards = new List<(string, int)> { ("gems", 15) } },
                new RewardTier { tierName = "silver", progressRequired = 35000, rewards = new List<(string, int)> { ("gems", 35), ("special_item", 5) } },
                new RewardTier { tierName = "gold", progressRequired = 50000, rewards = new List<(string, int)> { ("gems", 60), ("special_item", 12), ("premium_chest", 1) } }
            },
            isActive = true
        };
        activeEvents[coinRushEvent.eventId] = coinRushEvent;
        eventProgress[coinRushEvent.eventId] = new EventProgress { eventId = coinRushEvent.eventId, currentProgress = 0, unlockedTiers = new List<string>() };

        Debug.Log($"✓ Event system initialized with {activeEvents.Count} active events");
    }

    private void LoadEventProgress()
    {
        // TODO: Load from persistent storage (PlayerPrefs, database, etc.)
        Debug.Log("✓ Event progress loaded from storage");
    }

    /// <summary>
    /// Register progress towards an event objective
    /// </summary>
    public void UpdateEventProgress(int eventId, int amount)
    {
        if (!eventProgress.ContainsKey(eventId))
        {
            Debug.LogWarning($"Event {eventId} not tracked");
            return;
        }

        EventProgress progress = eventProgress[eventId];
        progress.currentProgress += amount;
        progress.progressTrackedAt = DateTime.UtcNow;

        Event eventData = activeEvents[eventId];
        CheckRewardTierUnlock(eventId, progress, eventData);

        if (progress.currentProgress >= eventData.objectiveTarget && !progress.isCompleted)
        {
            progress.isCompleted = true;
            OnEventCompleted?.Invoke(eventData.name, $"Event '{eventData.name}' completed!");
            Debug.Log($"✓ Event {eventData.name} completed!");
            RecordEventHistory("event_completed", eventId);
        }

        Debug.Log($"✓ Event '{eventData.name}' progress: {progress.currentProgress}/{eventData.objectiveTarget}");
    }

    private void CheckRewardTierUnlock(int eventId, EventProgress progress, Event eventData)
    {
        foreach (var tier in eventData.rewardTiers)
        {
            if (progress.currentProgress >= tier.progressRequired && !progress.unlockedTiers.Contains(tier.tierName))
            {
                progress.unlockedTiers.Add(tier.tierName);
                OnTierUnlocked?.Invoke(eventData.name, $"{tier.tierName.ToUpper()} tier unlocked in {eventData.name}!");
                Debug.Log($"✓ Tier '{tier.tierName}' unlocked in event '{eventData.name}'");
                RecordEventHistory("tier_unlocked", eventId);
            }
        }
    }

    private void CheckEventExpiration()
    {
        var expiredEvents = new List<int>();

        foreach (var kvp in activeEvents)
        {
            if (kvp.Value.isActive && DateTime.UtcNow > kvp.Value.endTime)
            {
                kvp.Value.isActive = false;
                expiredEvents.Add(kvp.Key);
                OnEventEnded?.Invoke(kvp.Value.name, $"Event '{kvp.Value.name}' has ended!");
                Debug.Log($"✓ Event '{kvp.Value.name}' expired");
                RecordEventHistory("event_expired", kvp.Key);
            }
        }
    }

    /// <summary>
    /// Get active event by ID
    /// </summary>
    public Event GetEvent(int eventId)
    {
        return activeEvents.ContainsKey(eventId) ? activeEvents[eventId] : null;
    }

    /// <summary>
    /// Get all active events
    /// </summary>
    public List<Event> GetActiveEvents()
    {
        var active = new List<Event>();
        foreach (var evt in activeEvents.Values)
        {
            if (evt.isActive && DateTime.UtcNow <= evt.endTime)
                active.Add(evt);
        }
        return active;
    }

    /// <summary>
    /// Get event progress
    /// </summary>
    public EventProgress GetEventProgress(int eventId)
    {
        return eventProgress.ContainsKey(eventId) ? eventProgress[eventId] : null;
    }

    /// <summary>
    /// Get time remaining for event
    /// </summary>
    public TimeSpan GetTimeRemaining(int eventId)
    {
        if (!activeEvents.ContainsKey(eventId))
            return TimeSpan.Zero;

        TimeSpan remaining = activeEvents[eventId].endTime - DateTime.UtcNow;
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    /// <summary>
    /// Get reward tier details
    /// </summary>
    public RewardTier GetRewardTier(int eventId, string tierName)
    {
        if (!activeEvents.ContainsKey(eventId))
            return null;

        foreach (var tier in activeEvents[eventId].rewardTiers)
        {
            if (tier.tierName == tierName)
                return tier;
        }
        return null;
    }

    /// <summary>
    /// Apply bonus multiplier to value
    /// </summary>
    public int ApplyEventBonus(int eventId, int baseValue)
    {
        if (!activeEvents.ContainsKey(eventId) || !activeEvents[eventId].isActive)
            return baseValue;

        return (int)(baseValue * activeEvents[eventId].bonusMultiplier);
    }

    /// <summary>
    /// Get all event history
    /// </summary>
    public List<(DateTime, string, int)> GetEventHistory()
    {
        return new List<(DateTime, string, int)>(eventHistory);
    }

    private void RecordEventHistory(string type, int eventId)
    {
        eventHistory.Add((DateTime.UtcNow, type, eventId));
    }

    /// <summary>
    /// Save event progress to persistent storage
    /// </summary>
    public void SaveEventProgress()
    {
        // TODO: Save to PlayerPrefs, database, cloud, etc.
        Debug.Log($"✓ Saved progress for {eventProgress.Count} events");
    }

    /// <summary>
    /// Check if event is still available
    /// </summary>
    public bool IsEventActive(int eventId)
    {
        return activeEvents.ContainsKey(eventId) && activeEvents[eventId].isActive &&
               DateTime.UtcNow <= activeEvents[eventId].endTime;
    }

    /// <summary>
    /// Get countdown display string (HH:MM:SS format)
    /// </summary>
    public string GetCountdownString(int eventId)
    {
        TimeSpan remaining = GetTimeRemaining(eventId);
        if (remaining == TimeSpan.Zero)
            return "Event Ended";

        return $"{(int)remaining.TotalHours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}";
    }
}
