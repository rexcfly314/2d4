using UnityEngine;

[CreateAssetMenu(menuName = "Rewards/HealReward")]
public sealed class HealReward : UpgradeReward
{
    [SerializeField, Min(0f)] private float amount = 30f;
    public override string Description => $"立即回血 {amount:0.##}";

    public override void Apply(PlayerUnit player, PlayerMovement movement)
    {
        player.Heal(amount);
    }
}
