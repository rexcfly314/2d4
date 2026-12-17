using UnityEngine;

[CreateAssetMenu(menuName = "Rewards/MaxHealthReward")]
public sealed class MaxHealthReward : UpgradeReward
{
    [SerializeField, Min(0f)] private float amount = 20f;
    public override string Description => $"生命上限 +{amount:0.##}";

    public override void Apply(PlayerUnit player, PlayerMovement movement)
    {
        player.SetMaxHealth(player.MaxHealth + amount, false);
    }
}
