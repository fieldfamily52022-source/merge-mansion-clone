# Integration Tests - End-to-End Flows

## Overview

This document defines comprehensive integration test scenarios for Merge Mansion, covering complete game flows from economy systems to Steam integration. These tests validate that systems interact correctly across the entire application stack.

---

## Integration Test Scenarios

### Scenario 1: Complete Game Flow

**Objective**: Validate the complete progression from game start through merge mechanics to level advancement and currency earning.

**Preconditions**:
- Fresh game state initialized
- Test account created
- Tutorial skippable

**Steps**:

1. Launch game and initialize first level
   - Verify initial board state matches level configuration
   - Confirm starting resource allocation is correct
   - Check UI elements render without errors

2. Perform first merge action
   - Drag two identical tiles to merge zone
   - Validate merge calculation and animation
   - Confirm merged tile appears at correct board position
   - Verify tile inventory updates

3. Complete level objectives
   - Execute required merge sequences
   - Reach level score threshold
   - Trigger level completion condition

4. Level advancement
   - Verify level-up notification displays
   - Confirm experience points awarded
   - Check unlocked features appear

5. Coin earning validation
   - Confirm coins awarded for level completion
   - Validate coin total in player profile
   - Check transaction logged in audit trail

**Expected Outcomes**:
- Game state transitions smoothly through each phase
- Coin total increases by expected amount
- Level completion data persists in database
- No errors in console logs

**Test Duration**: ~45 seconds

---

### Scenario 2: Economy Flow

**Objective**: Validate currency earning, bundle purchases, and gem acquisition chain.

**Preconditions**:
- Player account with 1000+ coins available
- Shop system operational
- Gem packages configured

**Steps**:

1. Earn coins through gameplay
   - Complete 3 consecutive levels
   - Track coin accumulation in real-time
   - Verify running total updates correctly

2. Navigate to shop interface
   - Open shop menu from main UI
   - Confirm all bundle listings render
   - Validate bundle prices display correctly

3. Purchase coin bundle
   - Select bundle (e.g., "Gold Pack: 500 coins")
   - Confirm purchase prompt displays
   - Approve transaction
   - Verify coin deduction from player account

4. Purchase gem bundle
   - Select gem package (e.g., "Crystal Pack: 50 gems")
   - Process payment
   - Validate gems added to inventory

5. Verify economy state
   - Check player balance reflects all transactions
   - Query transaction history for entries
   - Confirm no duplicate charges

**Expected Outcomes**:
- Coin total decreases by purchase amount
- Gem inventory increases appropriately
- All transactions recorded with timestamps
- Player balance matches calculated total

**Test Duration**: ~60 seconds

---

### Scenario 3: Achievement Flow

**Objective**: Validate achievement unlock, tracking, and reward claiming workflow.

**Preconditions**:
- Achievement system initialized
- 5+ test achievements defined
- Reward pool configured

**Steps**:

1. Perform achievement-triggering actions
   - Complete 10 merges in single level
   - Achieve specific board configuration
   - Accumulate currency thresholds

2. System detects achievement condition
   - Achievement unlock triggered by game state change
   - Event broadcast to achievement system
   - UI notified of new achievement

3. Achievement notification displays
   - Popup shows achievement details
   - Display earned reward quantity
   - Show achievement icon and description

4. User claims achievement reward
   - Click "Claim Reward" button
   - Verify reward type (coins, gems, boosters)
   - Confirm reward amount

5. Achievement marked as claimed
   - Achievement progress table updates
   - Reward removed from unclaimed pool
   - Achievement marked complete in profile

6. Verify persistence
   - Query database for achievement record
   - Confirm claimed status persists across sessions
   - Validate reward was applied to inventory

**Expected Outcomes**:
- Achievement appears in player profile
- Reward successfully transferred to inventory
- No duplicate rewards or claims
- Achievement state survives application restart

**Test Duration**: ~90 seconds

---

### Scenario 4: Event Flow

**Objective**: Validate timed event activation, objective tracking, and reward distribution.

**Preconditions**:
- Active event configured in database
- Event start time within test window
- Event rewards budgeted

**Steps**:

1. Event activation
   - Confirm event appears in UI within 30 seconds of start time
   - Display event name, timer, and objectives
   - Show event-specific visuals

2. Event objectives presented
   - List 3-5 event objectives
   - Show progress toward each objective
   - Display preview of rewards

3. Player completes objective
   - Execute gameplay actions toward objective
   - Objective progress updates in real-time
   - Completion notification displays

4. All objectives completed
   - Confirm final objective completion
   - Display "Event Complete" status
   - Present reward summary screen

5. Claim event rewards
   - User clicks "Claim All" or individual rewards
   - Rewards transferred to inventory
   - Event marked as completed

6. Event conclusion
   - Verify event UI disappears after end time
   - Confirm completion persists in event history
   - Check event rewards appear in transaction log

**Expected Outcomes**:
- Event displays at correct time
- Objectives track accurately
- Rewards distributed without duplication
- Event completion data persists

**Test Duration**: ~120 seconds (can be accelerated with time simulation)

---

### Scenario 5: Audio Flow

**Objective**: Validate audio system initialization, playback, volume control, and muting.

**Preconditions**:
- Audio system initialized
- BGM and SFX tracks loaded
- Audio devices available

**Steps**:

1. Initialize audio on game start
   - Confirm background music loads
   - Verify background track plays
   - Check audio output detected

2. Gameplay SFX triggers
   - Perform merge action
   - Confirm merge sound effect plays
   - Verify no audio overlap/clipping

3. Volume adjustment
   - Access audio settings menu
   - Adjust master volume slider to 50%
   - Confirm volume reduction audible
   - Increase volume to 100%
   - Confirm volume increase audible

4. BGM volume independent control
   - Adjust BGM volume separately
   - Confirm BGM responds correctly
   - Verify SFX volume unaffected

5. Mute functionality
   - Enable master mute toggle
   - Confirm all audio ceases
   - Perform merge action
   - Verify no sound plays
   - Disable mute
   - Confirm audio resumes

6. Audio persistence
   - Close and reopen game
   - Verify volume settings persist
   - Confirm mute state maintained

**Expected Outcomes**:
- Audio plays synchronously with events
- Volume adjustments apply immediately
- Mute state persists across sessions
- No audio errors in logs
- No resource leaks from audio playback

**Test Duration**: ~60 seconds

---

### Scenario 6: Steam Integration Flow

**Objective**: Validate Steam achievements sync, leaderboard submission, and cloud save functionality.

**Preconditions**:
- Steam integration initialized
- Test account with Steam configured
- Steam network connectivity
- Achievement credentials valid

**Steps**:

1. Game launch and Steam initialization
   - Verify Steam SDK initializes
   - Confirm player Steam ID retrieved
   - Check authentication successful

2. Achievement unlock and sync
   - Unlock achievement in-game ("First Merge")
   - Verify achievement event queued for Steam
   - Confirm Steam API call within 5 seconds
   - Query Steam servers for achievement
   - Validate achievement appears in Steam profile within 60 seconds

3. Leaderboard submission
   - Complete level with high score (1500 points)
   - Submit score to leaderboard via Steam API
   - Verify submission successful response
   - Query leaderboard for player entry
   - Confirm score appears ranked correctly

4. Cloud save initialization
   - Trigger game save event
   - Verify save data serialized correctly
   - Confirm Steam Cloud API called
   - Validate save data uploaded to Steam servers

5. Cloud save retrieval
   - Clear local save file
   - Restart application
   - Verify game queries Steam Cloud
   - Confirm save data downloaded
   - Validate game state matches saved data

6. Cross-session cloud sync
   - Play game and make progress
   - Trigger save operation
   - Wait for cloud upload completion
   - Simulate different device
   - Launch game, download cloud save
   - Verify progress matches previous session

**Expected Outcomes**:
- Achievements sync to Steam within 5 seconds
- Leaderboard rankings update correctly
- Cloud save uploads without errors
- Cloud save retrieves on new session
- No data loss or corruption
- Cross-device sync functions properly

**Test Duration**: ~180 seconds

---

## Test Environment Setup

### Mock Unity Objects

```csharp
public class MockGameManager : MonoBehaviour
{
    public static MockGameManager Instance { get; private set; }
    public int CurrentLevel { get; set; } = 1;
    public int PlayerCoins { get; set; } = 1000;
    public List<string> AchievementHistory { get; private set; } = new();
    
    private void Awake() => Instance = this;
    public void CompleteLevel() => CurrentLevel++;
    public void EarnCoins(int amount) => PlayerCoins += amount;
    public void UnlockAchievement(string id) => AchievementHistory.Add(id);
}

public class MockPlayerPrefs
{
    private static Dictionary<string, object> _data = new();
    
    public static void SetInt(string key, int value) => _data[key] = value;
    public static int GetInt(string key, int defaultValue) => 
        _data.ContainsKey(key) ? (int)_data[key] : defaultValue;
    public static void DeleteAll() => _data.Clear();
}

public class MockAudioSource : MonoBehaviour
{
    public AudioClip clip;
    public float volume = 1f;
    public bool mute = false;
    public bool isPlaying { get; private set; }
    
    public void Play() => isPlaying = true;
    public void Stop() => isPlaying = false;
}
```

### Test Data Fixtures

```json
{
  "testPlayer": {
    "id": "test-player-001",
    "level": 1,
    "coins": 1000,
    "gems": 50,
    "achievements": []
  },
  "testLevels": [
    {
      "id": 1,
      "name": "Spring Garden",
      "difficulty": "Easy",
      "boardSize": 5,
      "scoreTarget": 500
    }
  ],
  "testBundles": [
    {
      "id": "bundle-coins-500",
      "name": "Gold Pack",
      "coins": 500,
      "price": 4.99
    }
  ],
  "testAchievements": [
    {
      "id": "first-merge",
      "name": "First Merge",
      "rewardCoins": 100
    }
  ]
}
```

### Database Initialization

```sql
-- Test database setup
CREATE TABLE test_players (
    id VARCHAR(50) PRIMARY KEY,
    level INT DEFAULT 1,
    coins INT DEFAULT 0,
    gems INT DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE test_achievements (
    id VARCHAR(50) PRIMARY KEY,
    player_id VARCHAR(50),
    achievement_id VARCHAR(50),
    unlocked_at TIMESTAMP,
    claimed_at TIMESTAMP NULL,
    FOREIGN KEY (player_id) REFERENCES test_players(id)
);

INSERT INTO test_players VALUES ('test-player-001', 1, 1000, 50, NOW());
```

### Clean State Between Tests

```csharp
[TestFixture]
public class IntegrationTestBase
{
    [SetUp]
    public void Setup()
    {
        // Clear all test data
        MockPlayerPrefs.DeleteAll();
        GameManager.ResetInstance();
        AudioManager.ResetAudioState();
        
        // Initialize fresh test state
        DatabaseHelper.TruncateTestTables();
        DatabaseHelper.InsertTestFixtures();
    }
    
    [TearDown]
    public void TearDown()
    {
        // Cleanup after test
        Resources.UnloadUnusedAssets();
        GC.Collect();
    }
}
```

---

## Mocking Strategy for Unity

### Mock MonoBehaviour

```csharp
public class TestMonoBehaviour : MonoBehaviour
{
    private Queue<Action> _delayedActions = new();
    
    public void ExecuteAfterFrames(Action action, int frameCount)
    {
        StartCoroutine(ExecuteAfterFramesCoroutine(action, frameCount));
    }
    
    private IEnumerator ExecuteAfterFramesCoroutine(Action action, int frames)
    {
        for (int i = 0; i < frames; i++)
            yield return null;
        action?.Invoke();
    }
}
```

### Mock PlayerPrefs

```csharp
public static class MockPlayerPrefs
{
    private static Dictionary<string, string> _stringPrefs = new();
    private static Dictionary<string, int> _intPrefs = new();
    private static Dictionary<string, float> _floatPrefs = new();
    
    public static void SetString(string key, string value) => 
        _stringPrefs[key] = value;
    
    public static string GetString(string key, string defaultValue) =>
        _stringPrefs.ContainsKey(key) ? _stringPrefs[key] : defaultValue;
    
    public static void SetInt(string key, int value) => 
        _intPrefs[key] = value;
    
    public static int GetInt(string key, int defaultValue) =>
        _intPrefs.ContainsKey(key) ? _intPrefs[key] : defaultValue;
    
    public static void DeleteKey(string key)
    {
        _stringPrefs.Remove(key);
        _intPrefs.Remove(key);
        _floatPrefs.Remove(key);
    }
    
    public static void DeleteAll()
    {
        _stringPrefs.Clear();
        _intPrefs.Clear();
        _floatPrefs.Clear();
    }
}
```

### Mock Coroutines

```csharp
public class CoroutineRunner : MonoBehaviour
{
    private List<IEnumerator> _activeCoroutines = new();
    
    public new Coroutine StartCoroutine(IEnumerator routine)
    {
        _activeCoroutines.Add(routine);
        return base.StartCoroutine(routine);
    }
    
    public void SimulateFrame()
    {
        // Advance all active coroutines one frame
        foreach (var routine in _activeCoroutines.ToList())
        {
            if (!routine.MoveNext())
                _activeCoroutines.Remove(routine);
        }
    }
    
    public void StopAllCoroutines()
    {
        base.StopAllCoroutines();
        _activeCoroutines.Clear();
    }
}
```

### Mock AudioSource

```csharp
public class MockAudioManager
{
    private static Dictionary<string, MockAudioClip> _loadedClips = new();
    private static float _masterVolume = 1f;
    private static bool _isMuted = false;
    
    public static void PlaySFX(string clipId, float volume = 1f)
    {
        if (!_isMuted && _loadedClips.ContainsKey(clipId))
        {
            var clip = _loadedClips[clipId];
            clip.IsPlaying = true;
            clip.CurrentVolume = volume * _masterVolume;
        }
    }
    
    public static void SetMasterVolume(float volume) =>
        _masterVolume = Mathf.Clamp01(volume);
    
    public static void SetMuted(bool muted) => _isMuted = muted;
    
    public static float GetMasterVolume() => _masterVolume;
    
    public static bool GetMuted() => _isMuted;
    
    public static void RegisterClip(string id, MockAudioClip clip) =>
        _loadedClips[id] = clip;
}

public class MockAudioClip
{
    public string Id { get; set; }
    public float Duration { get; set; }
    public bool IsPlaying { get; set; }
    public float CurrentVolume { get; set; }
}
```

---

## CI/CD Integration Points

### GitHub Actions Trigger

```yaml
name: Integration Tests

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '6.0.x'
      
      - name: Restore dependencies
        run: dotnet restore
      
      - name: Run integration tests
        run: dotnet test --filter "Category=Integration" --no-restore --verbosity normal
```

### Test Result Reporting

```yaml
      - name: Publish test results
        uses: EnricoMi/publish-unit-test-result-action@v2
        if: always()
        with:
          files: '**/TestResults/*.trx'
          check_name: Integration Test Results
          comment_on: all
```

### Coverage Analysis

```yaml
      - name: Generate coverage report
        run: dotnet test /p:CollectCoverage=true /p:CoverageFormat=cobertura
      
      - name: Upload coverage
        uses: codecov/codecov-action@v3
        with:
          files: '**/coverage.cobertura.xml'
          flags: integration-tests
          fail_ci_if_error: false
```

### Artifact Collection

```yaml
      - name: Collect test artifacts
        if: failure()
        uses: actions/upload-artifact@v3
        with:
          name: integration-test-logs
          path: |
            **/TestResults/
            logs/
            screenshots/
```

---

## Performance Benchmarks

### Expected Execution Times

| Scenario | Target Time | Max Time | Notes |
|----------|-------------|----------|-------|
| Complete Game Flow | 45s | 60s | Includes UI animations |
| Economy Flow | 60s | 90s | Includes shop UI latency |
| Achievement Flow | 90s | 120s | Includes notification delays |
| Event Flow | 120s | 180s | Extendable with time simulation |
| Audio Flow | 60s | 90s | Depends on hardware audio latency |
| Steam Integration | 180s | 300s | Includes network latency |

### Resource Usage Limits

```
Memory: < 500 MB per test execution
CPU: < 80% during test runs
Disk I/O: < 100 MB test data per run
Network: < 10 MB for Steam integration tests
```

### Stress Test Scenarios

```csharp
[Test]
public void StressTest_RapidMerges()
{
    // Execute 100 consecutive merges within 5 seconds
    var sw = System.Diagnostics.Stopwatch.StartNew();
    for (int i = 0; i < 100; i++)
    {
        gameManager.ExecuteMerge(testTile1, testTile2);
    }
    sw.Stop();
    
    Assert.That(sw.ElapsedMilliseconds, Is.LessThan(5000));
    Assert.That(gameManager.PlayerCoins, Is.EqualTo(1000 + (100 * 10)));
}

[Test]
public void StressTest_ConcurrentAudioPlayback()
{
    // Play 50 audio clips simultaneously
    for (int i = 0; i < 50; i++)
    {
        audioManager.PlaySFX($"sfx-merge-{i}");
    }
    
    Assert.That(audioManager.ActiveClipCount, Is.EqualTo(50));
}
```

---

## Automated End-to-End Test Examples

### NUnit Integration Tests

```csharp
[TestFixture]
public class GameFlowIntegrationTests : IntegrationTestBase
{
    [Test]
    [Category("Integration")]
    public void TestCompleteGameFlow()
    {
        // Arrange
        var player = new TestPlayer { Level = 1, Coins = 1000 };
        gameManager.InitializePlayer(player);
        
        // Act
        gameManager.StartLevel(1);
        gameManager.ExecuteMerge(tile1, tile2);
        gameManager.ExecuteMerge(tile3, tile4);
        gameManager.CompleteLevel();
        
        // Assert
        Assert.That(player.Level, Is.EqualTo(2));
        Assert.That(player.Coins, Is.GreaterThan(1000));
        Assert.That(gameManager.IsLevelComplete(), Is.True);
    }
    
    [Test]
    [Category("Integration")]
    public void TestAchievementUnlock()
    {
        // Arrange
        var achievementSystem = new AchievementSystem();
        achievementSystem.RegisterAchievement("first-merge", 
            condition => condition.MergeCount == 1);
        
        // Act
        achievementSystem.OnMergeComplete(new MergeData { Count = 1 });
        
        // Assert
        Assert.That(achievementSystem.GetUnlockedAchievements(), 
            Contains.Item("first-merge"));
    }
}
```

### Playwright E2E Test Pattern

```javascript
import { test, expect } from '@playwright/test';

test.describe('Game Flow E2E', () => {
    test('should complete full game progression', async ({ page }) => {
        // Navigate to game
        await page.goto('http://localhost:3000/game');
        
        // Wait for game load
        await page.waitForSelector('[data-testid="game-board"]');
        
        // Start level
        await page.click('[data-testid="start-level-btn"]');
        
        // Verify board state
        const tiles = await page.locator('[data-testid="tile"]').count();
        expect(tiles).toBeGreaterThan(0);
        
        // Perform merge
        const tile1 = page.locator('[data-testid="tile"]').first();
        const tile2 = page.locator('[data-testid="tile"]').nth(1);
        
        await tile1.dragTo(tile2);
        
        // Verify merge result
        await expect(page.locator('[data-testid="merge-success"]'))
            .toBeVisible();
    });
});
```

### API Testing with RestSharp

```csharp
[Test]
public async Task TestEconomyFlowAsync()
{
    var client = new RestClient("http://localhost:5000");
    
    // Get player coins
    var getRequest = new RestRequest("/api/player/coins", Method.Get);
    var initialResponse = await client.ExecuteAsync<CoinResponse>(getRequest);
    int initialCoins = initialResponse.Data.Amount;
    
    // Earn coins
    var earnRequest = new RestRequest("/api/player/earn-coins", Method.Post);
    earnRequest.AddJsonBody(new { amount = 500 });
    var earnResponse = await client.ExecuteAsync<CoinResponse>(earnRequest);
    
    // Verify balance
    Assert.That(earnResponse.Data.Amount, Is.EqualTo(initialCoins + 500));
}
```

---

## Manual Testing Checklist

### Browser Compatibility

- [ ] Chrome 90+ (Desktop)
- [ ] Firefox 88+ (Desktop)
- [ ] Safari 14+ (macOS)
- [ ] Edge 90+ (Desktop)
- [ ] Mobile Safari (iOS 14+)
- [ ] Chrome Mobile (Android 10+)

### Device Compatibility

- [ ] Desktop (1920x1080)
- [ ] Laptop (1366x768)
- [ ] Tablet (iPad Pro 12.9")
- [ ] Tablet (Samsung Galaxy Tab)
- [ ] Phone (iPhone 13)
- [ ] Phone (Samsung Galaxy S21)

### Accessibility Testing

- [ ] Keyboard navigation functional
- [ ] Screen reader announces UI elements
- [ ] Color contrast ratios meet WCAG AA
- [ ] Touch targets >= 44x44 pixels on mobile
- [ ] Focus indicators visible
- [ ] Alt text on images present

### Usability Testing

- [ ] First-time user can complete tutorial
- [ ] Controls responsive to input
- [ ] Loading states visible to user
- [ ] Error messages clear and actionable
- [ ] Confirmation required for irreversible actions
- [ ] Undo functionality available where appropriate
- [ ] Settings persist after session restart

---

## Test Execution Commands

```bash
# Run all integration tests
dotnet test --filter "Category=Integration"

# Run specific test class
dotnet test --filter "FullyQualifiedName~GameFlowIntegrationTests"

# Run with coverage
dotnet test /p:CollectCoverage=true /p:CoverageFormat=cobertura

# Run Playwright tests
npx playwright test --project=chromium

# Run stress tests only
dotnet test --filter "Category=StressTest"

# Continuous integration run
dotnet test --filter "Category=Integration" --verbosity=detailed --logger:trx
```

---

## Troubleshooting Integration Tests

**Test Times Out**: Increase timeout in test configuration or verify mock implementations are progressing through routines correctly.

**Mock Data Not Persisting**: Ensure `TearDown()` is called and test isolation is maintained between runs.

**Audio Tests Fail in CI**: GitHub Actions runners may lack audio devices; mock audio system completely in CI environment.

**Steam Integration Offline**: Configure offline Steam mode in test environment or mock Steam API calls entirely.

**Flaky Timing Tests**: Add buffer time to assertions and use `WaitForCondition()` instead of fixed delays.

---

## Related Documentation

- Development Setup: `/docs/setup.md`
- Unit Test Guide: `/docs/unit-tests.md`
- CI/CD Pipeline: `/docs/ci-cd.md`
- Performance Testing: `/docs/performance-benchmarks.md`
