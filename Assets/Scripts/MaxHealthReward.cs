using UnityEngine;

public sealed class MaxHealthReward : UpgradeReward
{
    [SerializeField, Min(0f)] private float amount = 20f;
    public override string Description => $"最大生命與目前生命 +{amount:0.##}";

    // 舊版資產相容用，請改建 StatUpgradeReward 資產後移除此類別。
    public override bool TryApply(PlayerUpgradeStats stats)
    {
        if (!CanApply(stats)) return false;
        stats.IncreaseMaxHealth(amount);
        return true;
    }

    public override bool CanApply(PlayerUpgradeStats stats) =>
        base.CanApply(stats) && amount > 0f;
}

