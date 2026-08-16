// Mock Unity dependencies
class GameObject {
  constructor(name = 'GameObject') {
    this.name = name;
    this.active = true;
    this.components = new Map();
  }

  AddComponent(componentType) {
    const component = new componentType();
    this.components.set(componentType.name, component);
    return component;
  }

  GetComponent(componentType) {
    return this.components.get(componentType.name) || null;
  }

  SetActive(active) {
    this.active = active;
  }
}

class MonoBehaviour {
  constructor() {
    this.enabled = true;
    this.gameObject = new GameObject();
  }
}

// System Implementations
class ProgressionSystem {
  constructor() {
    this.level = 1;
    this.experience = 0;
    this.coins = 0;
    this.experienceThresholds = [0, 100, 250, 450, 700, 1000];
  }

  addExperience(amount) {
    if (amount < 0) throw new Error('Experience cannot be negative');
    this.experience += amount;
    this.updateLevel();
  }

  updateLevel() {
    while (this.level < this.experienceThresholds.length &&
           this.experience >= this.experienceThresholds[this.level - 1]) {
      this.level++;
      this.awardCoinsForLevel();
    }
  }

  awardCoinsForLevel() {
    const coins = this.calculateCoinReward(this.level);
    this.coins += coins;
  }

  calculateCoinReward(level) {
    return Math.floor(10 * Math.pow(1.15, level - 1));
  }

  reset() {
    this.level = 1;
    this.experience = 0;
    this.coins = 0;
  }

  getState() {
    return { level: this.level, experience: this.experience, coins: this.coins };
  }
}

class MergeSystem {
  constructor() {
    this.mergeHistory = [];
    this.itemTypes = new Set(['tree', 'flower', 'stone', 'water']);
  }

  validateMerge(items) {
    if (!Array.isArray(items) || items.length === 0) {
      throw new Error('Items must be a non-empty array');
    }

    if (items.length < 2) {
      throw new Error('Merge requires at least 2 items');
    }

    const types = new Set(items.map(item => item.type));
    if (types.size > 1) {
      throw new Error('Cannot merge different item types');
    }

    if (!this.itemTypes.has(items[0].type)) {
      throw new Error('Invalid item type');
    }

    return true;
  }

  performMerge(items, cellPositions) {
    this.validateMerge(items);

    if (cellPositions.length !== items.length) {
      throw new Error('Cell positions must match item count');
    }

    for (const pos of cellPositions) {
      if (!this.isValidCellPosition(pos)) {
        throw new Error('Invalid cell position');
      }
    }

    const mergeResult = {
      timestamp: Date.now(),
      items: items,
      positions: cellPositions,
      resultLevel: items[0].level + 1
    };

    this.mergeHistory.push(mergeResult);
    return mergeResult;
  }

  is3WayMerge(items) {
    return items.length === 3;
  }

  is2WayMerge(items) {
    return items.length === 2;
  }

  isValidCellPosition(pos) {
    return pos.x >= 0 && pos.x < 10 && pos.y >= 0 && pos.y < 10;
  }

  getMergeHistory() {
    return [...this.mergeHistory];
  }

  reset() {
    this.mergeHistory = [];
  }
}

class EconomySystem {
  constructor() {
    this.coins = 1000;
    this.gems = 50;
    this.transactionHistory = [];
    this.bundles = {
      small: { gems: 10, coins: 500 },
      medium: { gems: 25, coins: 1500 },
      large: { gems: 100, coins: 6000 }
    };
  }

  addCoins(amount) {
    if (amount < 0) throw new Error('Amount cannot be negative');
    this.coins += amount;
    this.recordTransaction('coin_add', amount);
  }

  spendCoins(amount) {
    if (amount < 0) throw new Error('Amount cannot be negative');
    if (this.coins < amount) throw new Error('Insufficient coins');
    this.coins -= amount;
    this.recordTransaction('coin_spend', amount);
  }

  addGems(amount) {
    if (amount < 0) throw new Error('Amount cannot be negative');
    this.gems += amount;
    this.recordTransaction('gem_add', amount);
  }

  spendGems(amount) {
    if (amount < 0) throw new Error('Amount cannot be negative');
    if (this.gems < amount) throw new Error('Insufficient gems');
    this.gems -= amount;
    this.recordTransaction('gem_spend', amount);
  }

  purchaseBundle(bundleType) {
    if (!this.bundles[bundleType]) throw new Error('Invalid bundle type');
    const bundle = this.bundles[bundleType];
    this.addCoins(bundle.coins);
    this.addGems(bundle.gems);
    this.recordTransaction('bundle_purchase', bundleType);
  }

  recordTransaction(type, data) {
    this.transactionHistory.push({
      type,
      data,
      timestamp: Date.now(),
      coinBalance: this.coins,
      gemBalance: this.gems
    });
  }

  getBalance() {
    return { coins: this.coins, gems: this.gems };
  }

  getTransactionHistory() {
    return [...this.transactionHistory];
  }

  reset() {
    this.coins = 1000;
    this.gems = 50;
    this.transactionHistory = [];
  }
}

class AchievementManager {
  constructor() {
    this.achievements = new Map();
    this.unlockedAchievements = new Set();
    this.progress = new Map();
    this.claimedRewards = new Set();
    this.initializeAchievements();
  }

  initializeAchievements() {
    this.achievements.set('level_10', { id: 'level_10', targetValue: 10, reward: 100, type: 'level' });
    this.achievements.set('merge_100', { id: 'merge_100', targetValue: 100, reward: 250, type: 'merge' });
    this.achievements.set('collect_1000', { id: 'collect_1000', targetValue: 1000, reward: 500, type: 'coins' });
    this.progress.set('level', 0);
    this.progress.set('merge', 0);
    this.progress.set('coins', 0);
  }

  updateProgress(type, amount) {
    if (amount < 0) throw new Error('Progress amount cannot be negative');
    const currentProgress = this.progress.get(type) || 0;
    this.progress.set(type, currentProgress + amount);
    this.checkAchievements(type);
  }

  checkAchievements(type) {
    for (const [id, achievement] of this.achievements) {
      if (achievement.type === type && !this.unlockedAchievements.has(id)) {
        const progress = this.progress.get(type) || 0;
        if (progress >= achievement.targetValue) {
          this.unlockAchievement(id);
        }
      }
    }
  }

  unlockAchievement(id) {
    if (!this.achievements.has(id)) throw new Error('Achievement not found');
    this.unlockedAchievements.add(id);
  }

  claimReward(id) {
    if (!this.unlockedAchievements.has(id)) throw new Error('Achievement not unlocked');
    if (this.claimedRewards.has(id)) throw new Error('Reward already claimed');
    this.claimedRewards.add(id);
    const achievement = this.achievements.get(id);
    return achievement.reward;
  }

  getUnlockedAchievements() {
    return Array.from(this.unlockedAchievements);
  }

  getProgress(type) {
    return this.progress.get(type) || 0;
  }

  reset() {
    this.unlockedAchievements.clear();
    this.claimedRewards.clear();
    this.progress.clear();
    this.initializeAchievements();
  }
}

class EventSystem {
  constructor() {
    this.events = new Map();
    this.eventQueue = [];
    this.rewards = new Map();
  }

  createEvent(id, duration) {
    if (duration <= 0) throw new Error('Duration must be positive');
    const event = {
      id,
      startTime: Date.now(),
      endTime: Date.now() + duration,
      duration,
      active: true,
      rewards: {}
    };
    this.events.set(id, event);
    this.eventQueue.push(event);
    return event;
  }

  isEventExpired(eventId) {
    const event = this.events.get(eventId);
    if (!event) throw new Error('Event not found');
    return Date.now() > event.endTime;
  }

  getActiveEvents() {
    const active = [];
    for (const [id, event] of this.events) {
      if (!this.isEventExpired(id)) {
        active.push(event);
      }
    }
    return active;
  }

  addEventReward(eventId, rewardType, amount) {
    const event = this.events.get(eventId);
    if (!event) throw new Error('Event not found');
    if (this.isEventExpired(eventId)) throw new Error('Event has expired');
    event.rewards[rewardType] = (event.rewards[rewardType] || 0) + amount;
  }

  distributeRewards(eventId, userId) {
    const event = this.events.get(eventId);
    if (!event) throw new Error('Event not found');
    const key = `${eventId}_${userId}`;
    if (this.rewards.has(key)) throw new Error('Rewards already distributed');
    this.rewards.set(key, event.rewards);
    return event.rewards;
  }

  checkEventOverlap(event1Id, event2Id) {
    const e1 = this.events.get(event1Id);
    const e2 = this.events.get(event2Id);
    if (!e1 || !e2) throw new Error('Event not found');
    return !(e1.endTime < e2.startTime || e2.endTime < e1.startTime);
  }

  getEventCount() {
    return this.events.size;
  }

  reset() {
    this.events.clear();
    this.eventQueue = [];
    this.rewards.clear();
  }
}

// Tests
describe('ProgressionSystem', () => {
  let system;

  beforeEach(() => {
    system = new ProgressionSystem();
  });

  afterEach(() => {
    system.reset();
  });

  describe('Level Calculations', () => {
    test('should start at level 1 with 0 experience', () => {
      expect(system.level).toBe(1);
      expect(system.experience).toBe(0);
    });

    test('should award coins at level 1', () => {
      system.level = 1;
      system.awardCoinsForLevel();
      expect(system.coins).toBeGreaterThan(0);
    });

    test('should award coins at level 100', () => {
      system.level = 100;
      const coinsAtLevel100 = system.calculateCoinReward(100);
      expect(coinsAtLevel100).toBeGreaterThan(system.calculateCoinReward(1));
    });

    test('should award coins at level 1000', () => {
      system.level = 1000;
      const coinsAtLevel1000 = system.calculateCoinReward(1000);
      expect(coinsAtLevel1000).toBeGreaterThan(0);
    });

    test('should verify exponential scaling', () => {
      const level1 = system.calculateCoinReward(1);
      const level10 = system.calculateCoinReward(10);
      const level100 = system.calculateCoinReward(100);
      expect(level10).toBeGreaterThan(level1);
      expect(level100).toBeGreaterThan(level10);
      expect(level10 / level1).toBeCloseTo(Math.pow(1.15, 9), 1);
    });

    test('should reject negative experience', () => {
      expect(() => system.addExperience(-10)).toThrow('Experience cannot be negative');
    });

    test('should handle zero experience', () => {
      expect(() => system.addExperience(0)).not.toThrow();
      expect(system.experience).toBe(0);
    });
  });

  describe('State Persistence', () => {
    test('should return complete state', () => {
      system.addExperience(100);
      const state = system.getState();
      expect(state).toHaveProperty('level');
      expect(state).toHaveProperty('experience');
      expect(state).toHaveProperty('coins');
    });

    test('should reset to initial state', () => {
      system.level = 50;
      system.experience = 500;
      system.coins = 1000;
      system.reset();
      expect(system.level).toBe(1);
      expect(system.experience).toBe(0);
      expect(system.coins).toBe(0);
    });
  });

  describe('Progress Tracking', () => {
    test('should accumulate experience', () => {
      system.addExperience(50);
      expect(system.experience).toBe(50);
      system.addExperience(50);
      expect(system.experience).toBe(100);
    });

    test('should level up on threshold', () => {
      system.addExperience(100);
      expect(system.level).toBeGreaterThan(1);
    });
  });
});

describe('MergeSystem', () => {
  let system;

  beforeEach(() => {
    system = new MergeSystem();
  });

  afterEach(() => {
    system.reset();
  });

  describe('Valid Operations', () => {
    test('should perform valid 3-way merge', () => {
      const items = [
        { type: 'tree', level: 1 },
        { type: 'tree', level: 1 },
        { type: 'tree', level: 1 }
      ];
      const positions = [
        { x: 0, y: 0 },
        { x: 1, y: 0 },
        { x: 2, y: 0 }
      ];
      const result = system.performMerge(items, positions);
      expect(result.resultLevel).toBe(2);
      expect(system.mergeHistory.length).toBe(1);
    });

    test('should detect 3-way merge', () => {
      const items = [{ type: 'flower', level: 1 }, { type: 'flower', level: 1 }, { type: 'flower', level: 1 }];
      expect(system.is3WayMerge(items)).toBe(true);
    });

    test('should perform 2-way merge', () => {
      const items = [
        { type: 'stone', level: 1 },
        { type: 'stone', level: 1 }
      ];
      const positions = [{ x: 0, y: 0 }, { x: 1, y: 0 }];
      const result = system.performMerge(items, positions);
      expect(result.resultLevel).toBe(2);
    });

    test('should detect 2-way merge', () => {
      const items = [{ type: 'water', level: 1 }, { type: 'water', level: 1 }];
      expect(system.is2WayMerge(items)).toBe(true);
    });
  });

  describe('Invalid Operations', () => {
    test('should reject empty items array', () => {
      expect(() => system.validateMerge([])).toThrow('Items must be a non-empty array');
    });

    test('should reject single item', () => {
      const items = [{ type: 'tree', level: 1 }];
      expect(() => system.validateMerge(items)).toThrow('Merge requires at least 2 items');
    });

    test('should reject different item types', () => {
      const items = [
        { type: 'tree', level: 1 },
        { type: 'flower', level: 1 }
      ];
      expect(() => system.validateMerge(items)).toThrow('Cannot merge different item types');
    });

    test('should reject invalid item type', () => {
      const items = [
        { type: 'unknown', level: 1 },
        { type: 'unknown', level: 1 }
      ];
      expect(() => system.validateMerge(items)).toThrow('Invalid item type');
    });

    test('should reject invalid cell positions', () => {
      const items = [
        { type: 'tree', level: 1 },
        { type: 'tree', level: 1 }
      ];
      const positions = [{ x: 0, y: 0 }, { x: 11, y: 0 }];
      expect(() => system.performMerge(items, positions)).toThrow('Invalid cell position');
    });

    test('should reject mismatched position count', () => {
      const items = [
        { type: 'flower', level: 1 },
        { type: 'flower', level: 1 }
      ];
      const positions = [{ x: 0, y: 0 }];
      expect(() => system.performMerge(items, positions)).toThrow('Cell positions must match item count');
    });
  });

  describe('Cell Boundary Checks', () => {
    test('should accept valid corner positions', () => {
      const items = [
        { type: 'stone', level: 1 },
        { type: 'stone', level: 1 }
      ];
      const positions = [{ x: 0, y: 0 }, { x: 9, y: 9 }];
      expect(() => system.performMerge(items, positions)).not.toThrow();
    });

    test('should reject negative x coordinate', () => {
      const items = [{ type: 'water', level: 1 }, { type: 'water', level: 1 }];
      const positions = [{ x: -1, y: 0 }, { x: 0, y: 0 }];
      expect(() => system.performMerge(items, positions)).toThrow('Invalid cell position');
    });

    test('should reject negative y coordinate', () => {
      const items = [{ type: 'tree', level: 1 }, { type: 'tree', level: 1 }];
      const positions = [{ x: 0, y: -1 }, { x: 0, y: 0 }];
      expect(() => system.performMerge(items, positions)).toThrow('Invalid cell position');
    });

    test('should reject x coordinate at boundary', () => {
      const items = [{ type: 'flower', level: 1 }, { type: 'flower', level: 1 }];
      const positions = [{ x: 10, y: 0 }, { x: 0, y: 0 }];
      expect(() => system.performMerge(items, positions)).toThrow('Invalid cell position');
    });

    test('should reject y coordinate at boundary', () => {
      const items = [{ type: 'stone', level: 1 }, { type: 'stone', level: 1 }];
      const positions = [{ x: 0, y: 10 }, { x: 0, y: 0 }];
      expect(() => system.performMerge(items, positions)).toThrow('Invalid cell position');
    });
  });

  describe('State Persistence', () => {
    test('should maintain merge history', () => {
      const items = [{ type: 'tree', level: 1 }, { type: 'tree', level: 1 }];
      const positions = [{ x: 0, y: 0 }, { x: 1, y: 0 }];
      system.performMerge(items, positions);
      system.performMerge(items, positions);
      const history = system.getMergeHistory();
      expect(history.length).toBe(2);
    });

    test('should reset merge history', () => {
      const items = [{ type: 'tree', level: 1 }, { type: 'tree', level: 1 }];
      const positions = [{ x: 0, y: 0 }, { x: 1, y: 0 }];
      system.performMerge(items, positions);
      system.reset();
      expect(system.getMergeHistory().length).toBe(0);
    });
  });
});

describe('EconomySystem', () => {
  let system;

  beforeEach(() => {
    system = new EconomySystem();
  });

  afterEach(() => {
    system.reset();
  });

  describe('Coin Operations', () => {
    test('should add coins', () => {
      system.addCoins(100);
      expect(system.coins).toBe(1100);
    });

    test('should spend coins with sufficient funds', () => {
      system.spendCoins(100);
      expect(system.coins).toBe(900);
    });

    test('should reject spending with insufficient funds', () => {
      expect(() => system.spendCoins(2000)).toThrow('Insufficient coins');
    });

    test('should reject negative coin addition', () => {
      expect(() => system.addCoins(-100)).toThrow('Amount cannot be negative');
    });

    test('should reject negative coin spending', () => {
      expect(() => system.spendCoins(-100)).toThrow('Amount cannot be negative');
    });

    test('should handle zero coins', () => {
      system.addCoins(0);
      expect(system.coins).toBe(1000);
    });
  });

  describe('Gem Operations', () => {
    test('should add gems', () => {
      system.addGems(10);
      expect(system.gems).toBe(60);
    });

    test('should spend gems with sufficient funds', () => {
      system.spendGems(10);
      expect(system.gems).toBe(40);
    });

    test('should reject spending with insufficient gems', () => {
      expect(() => system.spendGems(100)).toThrow('Insufficient gems');
    });

    test('should reject negative gem addition', () => {
      expect(() => system.addGems(-5)).toThrow('Amount cannot be negative');
    });

    test('should reject negative gem spending', () => {
      expect(() => system.spendGems(-5)).toThrow('Amount cannot be negative');
    });
  });

  describe('Bundle Purchases', () => {
    test('should validate small bundle', () => {
      system.purchaseBundle('small');
      expect(system.coins).toBe(1500);
      expect(system.gems).toBe(60);
    });

    test('should validate medium bundle', () => {
      system.purchaseBundle('medium');
      expect(system.coins).toBe(2500);
      expect(system.gems).toBe(75);
    });

    test('should validate large bundle', () => {
      system.purchaseBundle('large');
      expect(system.coins).toBe(7000);
      expect(system.gems).toBe(150);
    });

    test('should reject invalid bundle type', () => {
      expect(() => system.purchaseBundle('invalid')).toThrow('Invalid bundle type');
    });
  });

  describe('Transaction History', () => {
    test('should record coin addition', () => {
      system.addCoins(50);
      const history = system.getTransactionHistory();
      expect(history[history.length - 1].type).toBe('coin_add');
    });

    test('should record coin spending', () => {
      system.spendCoins(50);
      const history = system.getTransactionHistory();
      expect(history[history.length - 1].type).toBe('coin_spend');
    });

    test('should track transaction timestamp', () => {
      const beforeTime = Date.now();
      system.addCoins(50);
      const afterTime = Date.now();
      const history = system.getTransactionHistory();
      const transaction = history[history.length - 1];
      expect(transaction.timestamp).toBeGreaterThanOrEqual(beforeTime);
      expect(transaction.timestamp).toBeLessThanOrEqual(afterTime);
    });

    test('should maintain balance snapshot in transaction', () => {
      system.addCoins(100);
      system.addGems(10);
      const history = system.getTransactionHistory();
      const lastTransaction = history[history.length - 1];
      expect(lastTransaction.coinBalance).toBe(system.coins);
      expect(lastTransaction.gemBalance).toBe(system.gems);
    });
  });

  describe('Balance Queries', () => {
    test('should return current balance', () => {
      const balance = system.getBalance();
      expect(balance.coins).toBe(1000);
      expect(balance.gems).toBe(50);
    });

    test('should reflect changes in balance', () => {
      system.addCoins(200);
      system.addGems(20);
      const balance = system.getBalance();
      expect(balance.coins).toBe(1200);
      expect(balance.gems).toBe(70);
    });
  });

  describe('State Persistence', () => {
    test('should reset to initial state', () => {
      system.addCoins(500);
      system.addGems(100);
      system.reset();
      expect(system.coins).toBe(1000);
      expect(system.gems).toBe(50);
      expect(system.getTransactionHistory().length).toBe(0);
    });
  });
});

describe('AchievementManager', () => {
  let manager;

  beforeEach(() => {
    manager = new AchievementManager();
  });

  afterEach(() => {
    manager.reset();
  });

  describe('Achievement Unlock', () => {
    test('should unlock achievement at target value', () => {
      manager.updateProgress('level', 10);
      expect(manager.getUnlockedAchievements()).toContain('level_10');
    });

    test('should not unlock below target value', () => {
      manager.updateProgress('level', 5);
      expect(manager.getUnlockedAchievements()).not.toContain('level_10');
    });

    test('should unlock with exact target value', () => {
      manager.updateProgress('merge', 100);
      expect(manager.getUnlockedAchievements()).toContain('merge_100');
    });

    test('should unlock with value exceeding target', () => {
      manager.updateProgress('coins', 1500);
      expect(manager.getUnlockedAchievements()).toContain('collect_1000');
    });
  });

  describe('Progress Accumulation', () => {
    test('should accumulate progress', () => {
      manager.updateProgress('level', 5);
      manager.updateProgress('level', 3);
      expect(manager.getProgress('level')).toBe(8);
    });

    test('should reject negative progress', () => {
      expect(() => manager.updateProgress('level', -5)).toThrow('Progress amount cannot be negative');
    });

    test('should handle zero progress', () => {
      manager.updateProgress('level', 0);
      expect(manager.getProgress('level')).toBe(0);
    });
  });

  describe('Multiple Unlocks', () => {
    test('should unlock multiple achievements', () => {
      manager.updateProgress('level', 15);
      manager.updateProgress('merge', 120);
      manager.updateProgress('coins', 1200);
      const unlocked = manager.getUnlockedAchievements();
      expect(unlocked.length).toBe(3);
    });

    test('should prevent duplicate unlocks', () => {
      manager.updateProgress('level', 10);
      manager.updateProgress('level', 20);
      const unlocked = manager.getUnlockedAchievements();
      expect(unlocked.filter(a => a === 'level_10').length).toBe(1);
    });
  });

  describe('Reward Claiming', () => {
    test('should claim reward for unlocked achievement', () => {
      manager.updateProgress('level', 10);
      const reward = manager.claimReward('level_10');
      expect(reward).toBe(100);
    });

    test('should reject claiming unrewarded achievement', () => {
      expect(() => manager.claimReward('level_10')).toThrow('Achievement not unlocked');
    });

    test('should prevent double claiming', () => {
      manager.updateProgress('level', 10);
      manager.claimReward('level_10');
      expect(() => manager.claimReward('level_10')).toThrow('Reward already claimed');
    });

    test('should reject invalid achievement', () => {
      expect(() => manager.claimReward('invalid_achievement')).toThrow('Achievement not found');
    });
  });

  describe('State Persistence', () => {
    test('should reset achievements', () => {
      manager.updateProgress('level', 10);
      manager.reset();
      expect(manager.getUnlockedAchievements().length).toBe(0);
    });

    test('should reset progress', () => {
      manager.updateProgress('level', 10);
      manager.reset();
      expect(manager.getProgress('level')).toBe(0);
    });

    test('should clear claimed rewards on reset', () => {
      manager.updateProgress('level', 10);
      manager.claimReward('level_10');
      manager.reset();
      manager.updateProgress('level', 10);
      const reward = manager.claimReward('level_10');
      expect(reward).toBe(100);
    });
  });
});

describe('EventSystem', () => {
  let system;

  beforeEach(() => {
    system = new EventSystem();
  });

  afterEach(() => {
    system.reset();
  });

  describe('Event Creation', () => {
    test('should create event with positive duration', () => {
      const event = system.createEvent('event_1', 3600000);
      expect(event.id).toBe('event_1');
      expect(event.active).toBe(true);
    });

    test('should reject zero duration', () => {
      expect(() => system.createEvent('event_1', 0)).toThrow('Duration must be positive');
    });

    test('should reject negative duration', () => {
      expect(() => system.createEvent('event_1', -1000)).toThrow('Duration must be positive');
    });

    test('should store event in map', () => {
      system.createEvent('event_1', 3600000);
      expect(system.getEventCount()).toBe(1);
    });
  });

  describe('Event Expiration', () => {
    test('should detect non-expired event', async () => {
      const event = system.createEvent('event_1', 10000);
      await new Promise(resolve => setTimeout(resolve, 100));
      expect(system.isEventExpired('event_1')).toBe(false);
    });

    test('should detect expired event', async () => {
      const event = system.createEvent('event_1', 100);
      await new Promise(resolve => setTimeout(resolve, 200));
      expect(system.isEventExpired('event_1')).toBe(true);
    });

    test('should throw for non-existent event', () => {
      expect(() => system.isEventExpired('nonexistent')).toThrow('Event not found');
    });
  });

  describe('Event Overlap Handling', () => {
    test('should detect overlapping events', () => {
      system.createEvent('event_1', 5000);
      system.createEvent('event_2', 5000);
      expect(system.checkEventOverlap('event_1', 'event_2')).toBe(true);
    });

    test('should detect non-overlapping events', async () => {
      system.createEvent('event_1', 100);
      await new Promise(resolve => setTimeout(resolve, 150));
      system.createEvent('event_2', 100);
      expect(system.checkEventOverlap('event_1', 'event_2')).toBe(false);
    });

    test('should throw for missing events', () => {
      system.createEvent('event_1', 5000);
      expect(() => system.checkEventOverlap('event_1', 'missing')).toThrow('Event not found');
    });
  });

  describe('Reward Distribution', () => {
    test('should add reward to event', () => {
      system.createEvent('event_1', 3600000);
      system.addEventReward('event_1', 'coins', 100);
      const event = system.events.get('event_1');
      expect(event.rewards.coins).toBe(100);
    });

    test('should accumulate rewards', () => {
      system.createEvent('event_1', 3600000);
      system.addEventReward('event_1', 'coins', 100);
      system.addEventReward('event_1', 'coins', 50);
      const event = system.events.get('event_1');
      expect(event.rewards.coins).toBe(150);
    });

    test('should reject reward on expired event', async () => {
      system.createEvent('event_1', 100);
      await new Promise(resolve => setTimeout(resolve, 200));
      expect(() => system.addEventReward('event_1', 'coins', 100)).toThrow('Event has expired');
    });

    test('should distribute rewards to user', () => {
      system.createEvent('event_1', 3600000);
      system.addEventReward('event_1', 'coins', 100);
      system.addEventReward('event_1', 'gems', 10);
      const rewards = system.distributeRewards('event_1', 'user_1');
      expect(rewards.coins).toBe(100);
      expect(rewards.gems).toBe(10);
    });

    test('should prevent duplicate reward distribution', () => {
      system.createEvent('event_1', 3600000);
      system.addEventReward('event_1', 'coins', 100);
      system.distributeRewards('event_1', 'user_1');
      expect(() => system.distributeRewards('event_1', 'user_1')).toThrow('Rewards already distributed');
    });

    test('should allow same event reward to different users', () => {
      system.createEvent('event_1', 3600000);
      system.addEventReward('event_1', 'coins', 100);
      system.distributeRewards('event_1', 'user_1');
      const rewards = system.distributeRewards('event_1', 'user_2');
      expect(rewards.coins).toBe(100);
    });
  });

  describe('Active Events Query', () => {
    test('should return active events', () => {
      system.createEvent('event_1', 10000);
      system.createEvent('event_2', 10000);
      const active = system.getActiveEvents();
      expect(active.length).toBe(2);
    });

    test('should exclude expired events', async () => {
      system.createEvent('event_1', 100);
      await new Promise(resolve => setTimeout(resolve, 150));
      system.createEvent('event_2', 10000);
      const active = system.getActiveEvents();
      expect(active.length).toBe(1);
      expect(active[0].id).toBe('event_2');
    });
  });

  describe('State Persistence', () => {
    test('should reset events', () => {
      system.createEvent('event_1', 3600000);
      system.reset();
      expect(system.getEventCount()).toBe(0);
    });

    test('should clear rewards on reset', () => {
      system.createEvent('event_1', 3600000);
      system.addEventReward('event_1', 'coins', 100);
      system.distributeRewards('event_1', 'user_1');
      system.reset();
      expect(system.rewards.size).toBe(0);
    });
  });
});
