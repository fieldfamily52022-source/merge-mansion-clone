# Merge Mansion Game Systems API Documentation

## Table of Contents

1. [ProgressionSystem API](#progressionsystem-api)
2. [MergeSystem API](#mergesystem-api)
3. [EconomySystem API](#economysystem-api)
4. [AchievementManager API](#achievementmanager-api)
5. [EventSystem API](#eventsystem-api)
6. [AudioManager API](#audiomanager-api)
7. [ProceduralAssetGenerator API](#proceduraassetgenerator-api)
8. [SteamManager API](#steammanager-api)

---

## ProgressionSystem API

### Overview
Manages player progression through game levels, tracking level completion and in-game currency accumulation.

### GetLevel

**Signature:**
```csharp
Level GetLevel(int levelNumber)
```

**Parameters:**
- `levelNumber` (int): The level to retrieve (1-indexed). Must be between 1 and MaxLevel.

**Returns:**
- `Level`: A Level object containing layout, objectives, reward coins, and difficulty settings.

**Throws:**
- `ArgumentOutOfRangeException`: If levelNumber < 1 or levelNumber > MaxLevel
- `LevelNotFoundException`: If level data is corrupted or missing

**Example Usage:**
```csharp
var level = progressionSystem.GetLevel(5);
if (level != null)
{
    Debug.Log($"Level {level.Number}: {level.Name}");
    Debug.Log($"Difficulty: {level.Difficulty}");
}
```

**Performance Notes:**
- O(1) lookup via cached dictionary
- Level data lazy-loaded on first access
- Subsequent calls use memory cache (negligible overhead)

---

### CompleteLevel

**Signature:**
```csharp
void CompleteLevel(int levelNumber, int score)
```

**Parameters:**
- `levelNumber` (int): The level being completed (1-indexed)
- `score` (int): Player's score for this level (0-maxScore)

**Returns:**
- void

**Throws:**
- `ArgumentOutOfRangeException`: If score < 0 or score > maxLevelScore
- `InvalidLevelStateException`: If level already completed with same or higher score

**Triggers:**
- Unlocks next level (if applicable)
- Awards coins to economy system
- Updates achievement progress
- Triggers confetti effect on UI

**Example Usage:**
```csharp
try
{
    progressionSystem.CompleteLevel(5, 2500);
    Debug.Log("Level 5 completed!");
}
catch (InvalidLevelStateException)
{
    Debug.Log("Level already completed with higher score");
}
```

**Performance Notes:**
- O(n) where n = number of achievements to update
- Async coin reward animation handled separately
- Prevents duplicate completion checks via state validation

---

### GetCurrentLevel

**Signature:**
```csharp
int GetCurrentLevel()
```

**Parameters:**
- None

**Returns:**
- `int`: The highest level number completed + 1 (next playable level). Returns 1 if no levels completed.

**Example Usage:**
```csharp
int nextLevel = progressionSystem.GetCurrentLevel();
Debug.Log($"Player can play level {nextLevel}");
```

**Performance Notes:**
- O(1) cached value
- Updated only when levels are completed

---

### GetProgressPercentage

**Signature:**
```csharp
float GetProgressPercentage()
```

**Parameters:**
- None

**Returns:**
- `float`: Percentage of game completed (0.0-100.0). Based on current level / total levels.

**Example Usage:**
```csharp
float progress = progressionSystem.GetProgressPercentage();
progressBar.fillAmount = progress / 100f;
```

**Performance Notes:**
- O(1) calculation using cached current level

---

### GetCumulativeCoins

**Signature:**
```csharp
int GetCumulativeCoins(int upToLevel)
```

**Parameters:**
- `upToLevel` (int): Calculate cumulative coins earned through this level (inclusive)

**Returns:**
- `int`: Total coins earned from completing levels 1 through upToLevel

**Throws:**
- `ArgumentOutOfRangeException`: If upToLevel < 1

**Example Usage:**
```csharp
int coinsEarnedTo50 = progressionSystem.GetCumulativeCoins(50);
int coinsLevel10 = progressionSystem.GetCumulativeCoins(10);
```

**Performance Notes:**
- O(n) where n = upToLevel (iterates through level definitions)
- Consider caching frequently accessed thresholds

---

## MergeSystem API

### Overview
Handles game board state, tile placement, and merge mechanics for combining items.

### TryMerge

**Signature:**
```csharp
bool TryMerge(List<Vector2Int> selectedCells)
```

**Parameters:**
- `selectedCells` (List<Vector2Int>): Collection of board coordinates to merge. Must be 2-4 cells.

**Returns:**
- `bool`: true if merge succeeded and board updated; false if merge cannot be performed

**Validation:**
- Cells must be adjacent (no diagonal, unless configured)
- All cells must contain mergeable items (same tier)
- Must have minimum 2 cells, maximum 4 cells

**Side Effects:**
- Updates board state
- Creates merged item at first cell coordinate
- Triggers merge animation
- Awards coins to economy (if configured)

**Example Usage:**
```csharp
var cellsToMerge = new List<Vector2Int> 
{ 
    new Vector2Int(2, 3), 
    new Vector2Int(3, 3) 
};

if (mergeSystem.TryMerge(cellsToMerge))
{
    Debug.Log("Merge successful!");
}
else
{
    Debug.Log("Cannot merge selected cells");
}
```

**Error Cases:**
- `ArgumentNullException`: If selectedCells is null
- `ArgumentException`: If selectedCells empty or > 4 cells
- Invalid merge attempt returns false (does not throw)

**Performance Notes:**
- O(n) where n = number of selected cells (adjacency check)
- Board state updated in-memory only; persistence handled separately

---

### PlaceItem

**Signature:**
```csharp
void PlaceItem(int x, int y, int itemId, int level)
```

**Parameters:**
- `x` (int): Board column (0-indexed, 0 to boardWidth-1)
- `y` (int): Board row (0-indexed, 0 to boardHeight-1)
- `itemId` (int): Unique identifier for item type
- `level` (int): Item evolution level (1-based)

**Returns:**
- void

**Throws:**
- `ArgumentOutOfRangeException`: If x or y out of bounds, or level < 1
- `CellOccupiedException`: If target cell already contains an item

**Example Usage:**
```csharp
mergeSystem.PlaceItem(0, 0, itemId: 42, level: 1);
Debug.Log("Item placed at (0, 0)");
```

**Performance Notes:**
- O(1) cell access via 2D array

---

### GetCell

**Signature:**
```csharp
BoardItem GetCell(int x, int y)
```

**Parameters:**
- `x` (int): Board column (0-indexed)
- `y` (int): Board row (0-indexed)

**Returns:**
- `BoardItem`: Object containing itemId, level, and placement time. Returns null if cell is empty.

**Throws:**
- `ArgumentOutOfRangeException`: If x or y out of bounds

**Example Usage:**
```csharp
var item = mergeSystem.GetCell(2, 3);
if (item != null)
{
    Debug.Log($"Item ID: {item.ItemId}, Level: {item.Level}");
}
```

**Performance Notes:**
- O(1) array lookup

---

### CanMerge

**Signature:**
```csharp
bool CanMerge(List<Vector2Int> selectedCells)
```

**Parameters:**
- `selectedCells` (List<Vector2Int>): Cells to validate for merge eligibility

**Returns:**
- `bool`: true if merge is possible; false otherwise

**Validation Criteria:**
- All cells within board boundaries
- All cells contain items
- All items same type and tier
- Cells are adjacent
- Cell count between 2-4

**Example Usage:**
```csharp
if (mergeSystem.CanMerge(cellList))
{
    mergeButton.interactable = true;
}
```

**Performance Notes:**
- O(n log n) due to sorting for adjacency check
- Used for UI feedback; non-destructive

---

### ClearBoard

**Signature:**
```csharp
void ClearBoard()
```

**Parameters:**
- None

**Returns:**
- void

**Side Effects:**
- Removes all items from board
- Resets board to empty state
- Triggers reset animations

**Example Usage:**
```csharp
mergeSystem.ClearBoard();
Debug.Log("Board cleared for next level");
```

**Performance Notes:**
- O(n) where n = board size (w * h)

---

## EconomySystem API

### Overview
Manages in-game currency (coins and gems), purchases, and currency transactions with audit trail.

### AddCoins

**Signature:**
```csharp
void AddCoins(int amount, string source)
```

**Parameters:**
- `amount` (int): Coins to add (must be > 0)
- `source` (string): Reason/source identifier (e.g., "level_complete", "daily_reward")

**Returns:**
- void

**Throws:**
- `ArgumentException`: If amount <= 0

**Side Effects:**
- Updates player coin balance
- Logs transaction to audit trail
- Triggers coin gain animation
- May trigger milestone notifications

**Example Usage:**
```csharp
economySystem.AddCoins(500, "level_complete");
economySystem.AddCoins(100, "daily_bonus");
```

**Performance Notes:**
- O(1) balance update
- Audit logging is asynchronous

---

### SpendCoins

**Signature:**
```csharp
bool SpendCoins(int amount, string reason)
```

**Parameters:**
- `amount` (int): Coins to spend (must be > 0)
- `reason` (string): Transaction description (e.g., "power_up", "energy_refill")

**Returns:**
- `bool`: true if transaction succeeded; false if insufficient balance

**Throws:**
- `ArgumentException`: If amount <= 0

**Example Usage:**
```csharp
if (economySystem.SpendCoins(250, "power_up_purchase"))
{
    Debug.Log("Power-up purchased!");
}
else
{
    Debug.Log("Insufficient coins");
    ShowShopUI();
}
```

**Performance Notes:**
- O(1) transaction processing
- Prevents overdraft via balance check

---

### AddGems

**Signature:**
```csharp
void AddGems(int amount, string source)
```

**Parameters:**
- `amount` (int): Gems to add (must be > 0)
- `source` (string): Source identifier (e.g., "purchase", "achievement_reward")

**Returns:**
- void

**Throws:**
- `ArgumentException`: If amount <= 0

**Side Effects:**
- Updates gem balance
- Logs purchase (for analytics)
- May trigger milestone rewards

**Example Usage:**
```csharp
economySystem.AddGems(50, "iap_purchase");
```

**Performance Notes:**
- O(1) balance update
- IAP transactions logged for revenue tracking

---

### SpendGems

**Signature:**
```csharp
bool SpendGems(int amount, string reason)
```

**Parameters:**
- `amount` (int): Gems to spend (must be > 0)
- `reason` (string): Purpose (e.g., "energy_refill", "cosmetic_item")

**Returns:**
- `bool`: true if purchase succeeded; false if insufficient gems

**Throws:**
- `ArgumentException`: If amount <= 0

**Example Usage:**
```csharp
if (economySystem.SpendGems(15, "energy_refill"))
{
    RefillPlayerEnergy();
}
else
{
    ShowBuyGemsPopup();
}
```

**Performance Notes:**
- O(1) transaction processing
- Prevents overdraft via balance check

---

### PurchaseBundle

**Signature:**
```csharp
bool PurchaseBundle(string bundleId)
```

**Parameters:**
- `bundleId` (string): Identifier for bundle (e.g., "starter_pack", "weekly_deal")

**Returns:**
- `bool`: true if purchase successful; false if transaction failed

**Throws:**
- `BundleNotFoundException`: If bundleId does not exist
- `BundleExpiredException`: If time-limited bundle has expired

**Side Effects:**
- Deducts gems or coins based on bundle definition
- Grants bundle rewards (coins, items, boosters)
- Triggers purchase notification

**Example Usage:**
```csharp
if (economySystem.PurchaseBundle("starter_pack"))
{
    Debug.Log("Starter pack purchased!");
}
```

**Performance Notes:**
- O(1) bundle lookup
- Batch reward application O(n) where n = number of items in bundle

---

### GetPlayerCurrency

**Signature:**
```csharp
Currency GetPlayerCurrency()
```

**Parameters:**
- None

**Returns:**
- `Currency`: Object containing coins, gems, and high-water mark values

**Example Usage:**
```csharp
var currency = economySystem.GetPlayerCurrency();
coinDisplay.text = currency.Coins.ToString();
gemDisplay.text = currency.Gems.ToString();
```

**Performance Notes:**
- O(1) cached snapshot return

---

## AchievementManager API

### Overview
Tracks player progress toward achievements with multi-type support and reward claiming.

### UpdateProgress

**Signature:**
```csharp
void UpdateProgress(string type, int value)
```

**Parameters:**
- `type` (string): Achievement category (e.g., "levels_completed", "items_merged", "coins_spent")
- `value` (int): Amount to increment progress (must be > 0)

**Returns:**
- void

**Throws:**
- `ArgumentException`: If type not recognized or value <= 0

**Side Effects:**
- Updates achievement progress counters
- Completes achievements if thresholds met
- Triggers completion notifications
- Awards coins/gems to economy

**Example Usage:**
```csharp
achievementManager.UpdateProgress("levels_completed", 1);
achievementManager.UpdateProgress("items_merged", 3);
```

**Performance Notes:**
- O(k) where k = number of achievements of this type
- Async reward processing

---

### GetAllAchievements

**Signature:**
```csharp
List<Achievement> GetAllAchievements()
```

**Parameters:**
- None

**Returns:**
- `List<Achievement>`: Complete list of all achievements with progress and completion status

**Example Usage:**
```csharp
var achievements = achievementManager.GetAllAchievements();
foreach (var ach in achievements)
{
    Debug.Log($"{ach.Name}: {ach.Progress}/{ach.Threshold}");
}
```

**Performance Notes:**
- O(1) returns cached list
- Cache updated on each completion

---

### GetCompletionPercentage

**Signature:**
```csharp
float GetCompletionPercentage()
```

**Parameters:**
- None

**Returns:**
- `float`: Percentage of achievements completed (0.0-100.0)

**Example Usage:**
```csharp
float percent = achievementManager.GetCompletionPercentage();
achievementProgressBar.fillAmount = percent / 100f;
```

**Performance Notes:**
- O(n) calculation where n = total achievements
- Consider caching with invalidation on completion

---

### ClaimReward

**Signature:**
```csharp
void ClaimReward(string achievementId)
```

**Parameters:**
- `achievementId` (string): Unique identifier of achievement

**Returns:**
- void

**Throws:**
- `AchievementNotFoundException`: If achievementId invalid
- `RewardAlreadyClaimedException`: If reward already claimed

**Side Effects:**
- Grants coins/gems to player
- Marks achievement as reward-claimed
- Updates UI rewards state

**Example Usage:**
```csharp
try
{
    achievementManager.ClaimReward("ach_10_levels");
    Debug.Log("Reward claimed!");
}
catch (RewardAlreadyClaimedException)
{
    Debug.Log("Reward already claimed");
}
```

**Performance Notes:**
- O(1) achievement lookup and flag update

---

## EventSystem API

### Overview
Manages limited-time events with objectives, progress tracking, and time management.

### CreateEvent

**Signature:**
```csharp
void CreateEvent(EventData eventData)
```

**Parameters:**
- `eventData` (EventData): Object containing:
  - `EventId` (string): Unique event identifier
  - `Name` (string): Display name
  - `StartTime` (DateTime): Event start time (UTC)
  - `EndTime` (DateTime): Event end time (UTC)
  - `Objectives` (List<EventObjective>): Required tasks
  - `Rewards` (Currency): Completion rewards

**Returns:**
- void

**Throws:**
- `ArgumentException`: If EndTime <= StartTime or EventId already exists
- `InvalidOperationException`: If event already active

**Side Effects:**
- Adds event to active events list
- Notifies player of new event
- Starts event timer

**Example Usage:**
```csharp
var eventData = new EventData 
{
    EventId = "event_summer_sale",
    Name = "Summer Sale",
    StartTime = DateTime.UtcNow,
    EndTime = DateTime.UtcNow.AddDays(7),
    Rewards = new Currency { Coins = 1000 }
};
eventSystem.CreateEvent(eventData);
```

**Performance Notes:**
- O(1) event registration
- Timer overhead negligible

---

### GetActiveEvents

**Signature:**
```csharp
List<Event> GetActiveEvents()
```

**Parameters:**
- None

**Returns:**
- `List<Event>`: Events currently active (past start, before end time)

**Example Usage:**
```csharp
var activeEvents = eventSystem.GetActiveEvents();
foreach (var evt in activeEvents)
{
    Debug.Log($"Active: {evt.Name} ({evt.TimeRemaining.TotalSeconds}s left)");
}
```

**Performance Notes:**
- O(n) where n = total events (filters by time)
- Cache invalidates on each call

---

### CompleteEventObjective

**Signature:**
```csharp
void CompleteEventObjective(string eventId, string objectiveId)
```

**Parameters:**
- `eventId` (string): Event containing objective
- `objectiveId` (string): Objective to mark complete

**Returns:**
- void

**Throws:**
- `EventNotFoundException`: If eventId not found
- `ObjectiveNotFoundException`: If objectiveId not in event
- `ObjectiveAlreadyCompletedException`: If already completed

**Side Effects:**
- Updates objective progress
- Awards partial rewards if applicable
- Checks for full event completion

**Example Usage:**
```csharp
eventSystem.CompleteEventObjective("event_summer_sale", "obj_merge_100");
```

**Performance Notes:**
- O(m) where m = objectives in event (typically < 5)

---

### GetTimeRemaining

**Signature:**
```csharp
TimeSpan GetTimeRemaining(string eventId)
```

**Parameters:**
- `eventId` (string): Event to check

**Returns:**
- `TimeSpan`: Time until event ends. Returns negative TimeSpan if event expired.

**Throws:**
- `EventNotFoundException`: If eventId not found

**Example Usage:**
```csharp
var timeLeft = eventSystem.GetTimeRemaining("event_summer_sale");
if (timeLeft.TotalHours > 0)
{
    eventUI.TimeDisplay = $"{timeLeft.Hours}h {timeLeft.Minutes}m";
}
```

**Performance Notes:**
- O(1) datetime calculation

---

### IsEventActive

**Signature:**
```csharp
bool IsEventActive(string eventId)
```

**Parameters:**
- `eventId` (string): Event to check

**Returns:**
- `bool`: true if event is currently running; false if not started, expired, or not found

**Example Usage:**
```csharp
if (eventSystem.IsEventActive("event_summer_sale"))
{
    ShowEventUI();
}
```

**Performance Notes:**
- O(1) time comparison

---

## AudioManager API

### Overview
Manages music and sound effects with volume control and clip playback.

### PlayMusic

**Signature:**
```csharp
void PlayMusic(string clipKey, float duration)
```

**Parameters:**
- `clipKey` (string): Audio clip identifier (e.g., "menu_theme", "level_music")
- `duration` (float): Crossfade duration in seconds (0 = immediate)

**Returns:**
- void

**Throws:**
- `AudioClipNotFoundException`: If clipKey not found in audio library

**Behavior:**
- Stops current music
- Crossfades to new track over specified duration
- Plays music on loop

**Example Usage:**
```csharp
audioManager.PlayMusic("level_music_01", 1.5f);
audioManager.PlayMusic("menu_theme", 0f);
```

**Performance Notes:**
- Crossfade handled via AudioMixer (GPU)
- Multiple simultaneous crossfades supported

---

### PlaySFX

**Signature:**
```csharp
void PlaySFX(string clipKey, float pitch)
```

**Parameters:**
- `clipKey` (string): Sound effect identifier (e.g., "merge_success", "coin_collect")
- `pitch` (float): Pitch multiplier (0.5 = half speed, 1.0 = normal, 2.0 = double)

**Returns:**
- void

**Throws:**
- `AudioClipNotFoundException`: If clipKey not found

**Behavior:**
- Plays clip immediately at specified pitch
- Does not block or queue

**Example Usage:**
```csharp
audioManager.PlaySFX("merge_success", 1.0f);
audioManager.PlaySFX("coin_collect", 1.2f);
```

**Performance Notes:**
- O(1) clip lookup and playback
- Multiple SFX play simultaneously

---

### SetMusicVolume

**Signature:**
```csharp
void SetMusicVolume(float volume)
```

**Parameters:**
- `volume` (float): Volume level (0.0 = silent, 1.0 = max)

**Returns:**
- void

**Throws:**
- `ArgumentOutOfRangeException`: If volume < 0 or > 1

**Example Usage:**
```csharp
audioManager.SetMusicVolume(0.5f);
```

**Performance Notes:**
- O(1) mixer parameter update
- Smooth fade over ~100ms

---

### SetSFXVolume

**Signature:**
```csharp
void SetSFXVolume(float volume)
```

**Parameters:**
- `volume` (float): Volume level (0.0 = silent, 1.0 = max)

**Returns:**
- void

**Throws:**
- `ArgumentOutOfRangeException`: If volume < 0 or > 1

**Example Usage:**
```csharp
audioManager.SetSFXVolume(0.8f);
```

**Performance Notes:**
- O(1) mixer parameter update

---

### MuteAll / UnmuteAll

**Signature:**
```csharp
void MuteAll()
void UnmuteAll()
```

**Parameters:**
- None

**Returns:**
- void

**Behavior:**
- `MuteAll()`: Silences all audio (music + SFX)
- `UnmuteAll()`: Restores previous volume levels

**Example Usage:**
```csharp
audioManager.MuteAll(); // Game paused
audioManager.UnmuteAll(); // Game resumed
```

**Performance Notes:**
- O(1) mute state toggle
- Previous volumes retained for restoration

---

## ProceduralAssetGenerator API

### Overview
Generates and caches sprite assets procedurally for items based on type and tier.

### GenerateItemSprite

**Signature:**
```csharp
Sprite GenerateItemSprite(int itemType, int tier)
```

**Parameters:**
- `itemType` (int): Item category (0-100)
- `tier` (int): Evolution level (1-5)

**Returns:**
- `Sprite`: Generated sprite with dimensions optimized for board display

**Throws:**
- `ArgumentOutOfRangeException`: If itemType out of range or tier < 1

**Behavior:**
- Generates sprite using procedural algorithm
- Applies tier-specific coloring/effects
- Caches result automatically
- Multiple calls with same parameters use cache

**Example Usage:**
```csharp
var sprite = spriteGenerator.GenerateItemSprite(itemType: 5, tier: 2);
image.sprite = sprite;
```

**Performance Notes:**
- First call: ~50ms (generation)
- Subsequent calls: <1ms (cache lookup)
- Memory overhead ~500KB per 100 item types

---

### GetCachedSprite

**Signature:**
```csharp
Sprite GetCachedSprite(int itemId)
```

**Parameters:**
- `itemId` (int): Unique item instance identifier

**Returns:**
- `Sprite`: Cached sprite if available; null if not cached

**Example Usage:**
```csharp
var cachedSprite = spriteGenerator.GetCachedSprite(42);
if (cachedSprite != null)
{
    Debug.Log("Using cached sprite");
}
```

**Performance Notes:**
- O(1) cache lookup
- Non-destructive (does not generate if missing)

---

### CacheGeneratedSprite

**Signature:**
```csharp
void CacheGeneratedSprite(int itemId, Sprite sprite)
```

**Parameters:**
- `itemId` (int): Unique item identifier
- `sprite` (Sprite): Sprite to cache

**Returns:**
- void

**Throws:**
- `ArgumentNullException`: If sprite is null

**Example Usage:**
```csharp
var mySprite = GenerateCustomSprite();
spriteGenerator.CacheGeneratedSprite(42, mySprite);
```

**Performance Notes:**
- O(1) cache insertion

---

## SteamManager API

### Overview
Integrates with Steamworks API for achievements, leaderboards, and cloud saves.

### UnlockAchievement

**Signature:**
```csharp
void UnlockAchievement(string achievementId)
```

**Parameters:**
- `achievementId` (string): Steam achievement identifier (e.g., "ACH_FIRST_LEVEL")

**Returns:**
- void

**Throws:**
- `SteamNotInitializedException`: If Steam not initialized
- `AchievementNotFoundException`: If achievementId not in manifest

**Side Effects:**
- Unlocks achievement on Steam
- Triggers unlock notification
- May trigger platform-specific popup

**Example Usage:**
```csharp
steamManager.UnlockAchievement("ACH_FIRST_LEVEL");
```

**Performance Notes:**
- O(1) API call
- Async transmission to Steam servers

---

### SubmitScore

**Signature:**
```csharp
void SubmitScore(string leaderboardId, int score)
```

**Parameters:**
- `leaderboardId` (string): Leaderboard identifier (e.g., "LB_HIGH_SCORE")
- `score` (int): Score to submit (must be > 0)

**Returns:**
- void

**Throws:**
- `SteamNotInitializedException`: If Steam not initialized
- `LeaderboardNotFoundException`: If leaderboardId invalid
- `ArgumentException`: If score <= 0

**Side Effects:**
- Submits score to Steam leaderboards
- Updates player rank

**Example Usage:**
```csharp
steamManager.SubmitScore("LB_HIGH_SCORE", 5000);
```

**Performance Notes:**
- O(1) API call
- Async processing

---

### GetLeaderboard

**Signature:**
```csharp
List<LeaderboardEntry> GetLeaderboard(string leaderboardId, int limit = 10)
```

**Parameters:**
- `leaderboardId` (string): Leaderboard to fetch
- `limit` (int, optional): Number of top entries to return (default: 10, max: 100)

**Returns:**
- `List<LeaderboardEntry>`: List containing rank, username, and score

**Throws:**
- `SteamNotInitializedException`: If Steam not initialized
- `LeaderboardNotFoundException`: If leaderboardId invalid

**Example Usage:**
```csharp
var topScores = steamManager.GetLeaderboard("LB_HIGH_SCORE", 25);
foreach (var entry in topScores)
{
    Debug.Log($"{entry.Rank}. {entry.PlayerName}: {entry.Score}");
}
```

**Performance Notes:**
- O(n) where n = limit
- Results cached for 30 seconds

---

### SaveToCloud

**Signature:**
```csharp
bool SaveToCloud(string saveData)
```

**Parameters:**
- `saveData` (string): Serialized game state (JSON recommended)

**Returns:**
- `bool`: true if save successful; false if transmission failed

**Throws:**
- `SteamNotInitializedException`: If Steam not initialized
- `SaveDataTooLargeException`: If saveData exceeds 1MB

**Side Effects:**
- Uploads save file to Steam Cloud
- Syncs across devices

**Example Usage:**
```csharp
string jsonSave = JsonUtility.ToJson(gameState);
if (steamManager.SaveToCloud(jsonSave))
{
    Debug.Log("Save uploaded to Steam Cloud");
}
else
{
    Debug.Log("Cloud save failed, using local backup");
}
```

**Performance Notes:**
- Async upload (non-blocking)
- Typical upload time: 100-500ms depending on network

---

## Error Handling Strategy

All APIs follow consistent error handling:
- **Validation errors** (bad parameters): throw `ArgumentException` or typed exception
- **State errors** (invalid operation): throw custom exception (e.g., `CellOccupiedException`)
- **Not found errors**: throw `NotFoundException` variants
- **Resource errors** (network, Steam): return false or throw `InitializationException`

## Thread Safety

- All APIs are **NOT thread-safe** by default
- Access from main thread only unless explicitly documented
- Cloud operations (Steam saves, leaderboards) are async internally

## Versioning

This documentation reflects API v2.1.0 (release 2024-Q4).
