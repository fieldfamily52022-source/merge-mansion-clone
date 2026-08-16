using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages dual-currency economy: coins (earned in-game) and gems (premium currency)
/// Handles shop bundles, pricing, and transactions
/// </summary>
public class EconomySystem : MonoBehaviour
{
    [System.Serializable]
    public class ShopBundle
    {
        public int bundleId;
        public string name;
        public int coinCost;
        public int gemCost;
        public string description;
        public List<(string itemType, int quantity)> rewards;
        public bool isLimited;
        public DateTime expiresAt;
    }

    [System.Serializable]
    public class PlayerCurrency
    {
        public long coins;
        public int gems;
    }

    private PlayerCurrency playerCurrency = new PlayerCurrency { coins = 0, gems = 0 };
    private Dictionary<int, ShopBundle> shopBundles = new Dictionary<int, ShopBundle>();
    private List<(DateTime, string, int)> transactionHistory = new List<(DateTime, string, int)>();

    public static EconomySystem Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        InitializeShop();
        LoadPlayerCurrency();
    }

    private void InitializeShop()
    {
        // Starter bundle: 1000 coins
        shopBundles[1] = new ShopBundle
        {
            bundleId = 1,
            name = "Starter Pack",
            coinCost = 0,
            gemCost = 5,
            description = "1000 coins to start your journey",
            rewards = new List<(string, int)> { ("coins", 1000) },
            isLimited = false
        };

        // Standard bundle: 5000 coins
        shopBundles[2] = new ShopBundle
        {
            bundleId = 2,
            name = "Standard Bundle",
            coinCost = 0,
            gemCost = 20,
            description = "5000 coins for continued play",
            rewards = new List<(string, int)> { ("coins", 5000) },
            isLimited = false
        };

        // Deluxe bundle: 15000 coins + 50 gems
        shopBundles[3] = new ShopBundle
        {
            bundleId = 3,
            name = "Deluxe Bundle",
            coinCost = 0,
            gemCost = 50,
            description = "15000 coins + 50 bonus gems",
            rewards = new List<(string, int)> { ("coins", 15000), ("gems", 50) },
            isLimited = false
        };

        // Limited-time: 2x coin multiplier (24 hours)
        shopBundles[4] = new ShopBundle
        {
            bundleId = 4,
            name = "Double Coins (24h)",
            coinCost = 0,
            gemCost = 25,
            description = "Earn 2x coins for 24 hours",
            rewards = new List<(string, int)> { ("multiplier_2x", 1) },
            isLimited = true,
            expiresAt = DateTime.UtcNow.AddHours(24)
        };

        Debug.Log($"✓ Shop initialized with {shopBundles.Count} bundles");
    }

    private void LoadPlayerCurrency()
    {
        // TODO: Load from persistent storage (PlayerPrefs, database, etc.)
        // For now, start with demo values
        playerCurrency.coins = 500;
        playerCurrency.gems = 10;
    }

    /// <summary>
    /// Add coins to player account
    /// </summary>
    public void AddCoins(long amount, string source = "gameplay")
    {
        if (amount < 0)
        {
            Debug.LogWarning("Cannot add negative coins");
            return;
        }

        playerCurrency.coins += amount;
        RecordTransaction("coin_add", (int)Mathf.Min(amount, int.MaxValue));
        Debug.Log($"✓ Added {amount} coins (source: {source}). Total: {playerCurrency.coins}");
    }

    /// <summary>
    /// Spend coins
    /// </summary>
    public bool SpendCoins(long amount, string reason = "purchase")
    {
        if (amount < 0)
        {
            Debug.LogWarning("Cannot spend negative coins");
            return false;
        }

        if (playerCurrency.coins < amount)
        {
            Debug.LogWarning($"Insufficient coins: have {playerCurrency.coins}, need {amount}");
            return false;
        }

        playerCurrency.coins -= amount;
        RecordTransaction("coin_spend", (int)Mathf.Min(amount, int.MaxValue));
        Debug.Log($"✓ Spent {amount} coins ({reason}). Remaining: {playerCurrency.coins}");
        return true;
    }

    /// <summary>
    /// Add gems (premium currency)
    /// </summary>
    public void AddGems(int amount, string source = "purchase")
    {
        if (amount < 0)
        {
            Debug.LogWarning("Cannot add negative gems");
            return;
        }

        playerCurrency.gems += amount;
        RecordTransaction("gem_add", amount);
        Debug.Log($"✓ Added {amount} gems (source: {source}). Total: {playerCurrency.gems}");
    }

    /// <summary>
    /// Spend gems
    /// </summary>
    public bool SpendGems(int amount, string reason = "purchase")
    {
        if (amount < 0)
        {
            Debug.LogWarning("Cannot spend negative gems");
            return false;
        }

        if (playerCurrency.gems < amount)
        {
            Debug.LogWarning($"Insufficient gems: have {playerCurrency.gems}, need {amount}");
            return false;
        }

        playerCurrency.gems -= amount;
        RecordTransaction("gem_spend", amount);
        Debug.Log($"✓ Spent {amount} gems ({reason}). Remaining: {playerCurrency.gems}");
        return true;
    }

    /// <summary>
    /// Purchase a shop bundle
    /// </summary>
    public bool PurchaseBundle(int bundleId)
    {
        if (!shopBundles.ContainsKey(bundleId))
        {
            Debug.LogError($"Bundle {bundleId} not found");
            return false;
        }

        ShopBundle bundle = shopBundles[bundleId];

        // Check if limited-time bundle is still available
        if (bundle.isLimited && DateTime.UtcNow > bundle.expiresAt)
        {
            Debug.LogWarning($"Bundle {bundleId} '{bundle.name}' has expired");
            return false;
        }

        // Check currency requirements
        if (bundle.coinCost > 0 && !SpendCoins(bundle.coinCost, $"bundle_{bundleId}"))
            return false;

        if (bundle.gemCost > 0 && !SpendGems(bundle.gemCost, $"bundle_{bundleId}"))
        {
            if (bundle.coinCost > 0)
                AddCoins(bundle.coinCost, "refund"); // Refund coins if gem check fails
            return false;
        }

        // Apply rewards
        foreach (var (itemType, quantity) in bundle.rewards)
        {
            if (itemType == "coins")
                AddCoins(quantity, $"bundle_{bundle.name}");
            else if (itemType == "gems")
                AddGems(quantity, $"bundle_{bundle.name}");
            // TODO: Handle other reward types (multipliers, special items, etc.)
        }

        Debug.Log($"✓ Purchased bundle: {bundle.name}");
        RecordTransaction("bundle_purchase", bundleId);
        return true;
    }

    /// <summary>
    /// Get player currency status
    /// </summary>
    public (long coins, int gems) GetPlayerCurrency()
    {
        return (playerCurrency.coins, playerCurrency.gems);
    }

    /// <summary>
    /// Get shop bundle
    /// </summary>
    public ShopBundle GetBundle(int bundleId)
    {
        return shopBundles.ContainsKey(bundleId) ? shopBundles[bundleId] : null;
    }

    /// <summary>
    /// Get all active shop bundles
    /// </summary>
    public List<ShopBundle> GetActiveBundles()
    {
        var active = new List<ShopBundle>();
        foreach (var bundle in shopBundles.Values)
        {
            if (!bundle.isLimited || DateTime.UtcNow <= bundle.expiresAt)
                active.Add(bundle);
        }
        return active;
    }

    /// <summary>
    /// Get transaction history
    /// </summary>
    public List<(DateTime time, string type, int amount)> GetTransactionHistory()
    {
        return new List<(DateTime, string, int)>(transactionHistory);
    }

    private void RecordTransaction(string type, int amount)
    {
        transactionHistory.Add((DateTime.UtcNow, type, amount));
    }

    /// <summary>
    /// Calculate exchange rate (gems to coins)
    /// 1 gem = 100 coins approximately
    /// </summary>
    public long GemsToCoins(int gems)
    {
        return gems * 100L;
    }

    /// <summary>
    /// Save player currency (for persistence)
    /// </summary>
    public void SaveCurrency()
    {
        // TODO: Save to PlayerPrefs, database, cloud, etc.
        Debug.Log($"✓ Saved currency state: {playerCurrency.coins} coins, {playerCurrency.gems} gems");
    }
}
