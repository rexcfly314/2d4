using UnityEngine;

public sealed class MoveSpeedReward : UpgradeReward
{
    [SerializeField, Min(0f)] private float amount = 0.5f;
    public override string Description => $"移速 +{amount:0.##}";

    // 舊版資產相容用，請改建 StatUpgradeReward 資產後移除此類別。
    public override bool TryApply(PlayerUpgradeStats stats)
    {
        if (!CanApply(stats)) return false;
        stats.IncreaseMoveSpeed(amount);
        return true;
    }

    public override bool CanApply(PlayerUpgradeStats stats) =>
        base.CanApply(stats) && amount > 0f;
}

