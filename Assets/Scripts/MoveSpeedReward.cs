using UnityEngine;

[CreateAssetMenu(menuName = "Rewards/MoveSpeedReward")]
public sealed class MoveSpeedReward : UpgradeReward
{
    [SerializeField, Min(0f)] private float amount = 0.5f;
    public override string Description => $"移速 +{amount:0.##}";

    public override void Apply(PlayerUnit player, PlayerMovement movement)
    {
        movement.SetMoveSpeed(movement.MoveSpeed + amount);
    }
}
