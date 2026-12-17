using UnityEngine;

public sealed class HealReward : UpgradeReward
{
    [SerializeField, Min(0f)] private float amount = 30f;
    public override string Description => $"立即回血 {amount:0.##}";

    // 舊版資產相容用，請改建 StatUpgradeReward 資產後移除此類別。
    public override bool TryApply(PlayerUpgradeStats stats)
    {
        if (!CanApply(stats)) return false;
        stats.RestoreHealth(amount);
        return true;
    }

    public override bool CanApply(PlayerUpgradeStats stats) =>
        base.CanApply(stats) && amount > 0f && stats.CanHeal;
}

