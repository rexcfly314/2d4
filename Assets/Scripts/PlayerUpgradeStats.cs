using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerUnit))]
[RequireComponent(typeof(PlayerMovement))]
public sealed class PlayerUpgradeStats : MonoBehaviour
{
    private PlayerUnit player;
    private PlayerMovement movement;

    public float DamageBonus { get; private set; }
    public float RangeBonus { get; private set; }
    public float AttackIntervalMultiplier { get; private set; } = 1f;
    public float ProjectileSpeedMultiplier { get; private set; } = 1f;
    public float ProjectileLifetimeMultiplier { get; private set; } = 1f;
    public bool CanHeal => player != null && !player.IsDead && player.CurrentHealth < player.MaxHealth;
    public bool CanIncreaseAttackSpeed => AttackIntervalMultiplier > 0.01f;

    private void Awake()
    {
        player = GetComponent<PlayerUnit>();
        movement = GetComponent<PlayerMovement>();
    }

    public void IncreaseMaxHealth(float delta)
    {
        player.SetMaxHealth(player.MaxHealth + delta);
        player.Heal(delta);
    }

    public void RestoreHealth(float delta) => player.Heal(delta);
    public void IncreaseDamage(float delta) => DamageBonus += delta;
    public void IncreaseMoveSpeed(float delta) => movement.SetMoveSpeed(movement.MoveSpeed + delta);
    public void IncreaseRange(float delta) => RangeBonus += delta;

    public void IncreaseAttackSpeed(float percent)
    {
        AttackIntervalMultiplier = Mathf.Max(0.01f,
            AttackIntervalMultiplier * (1f - percent / 100f));
    }

    public void IncreaseProjectileSpeed(float percent)
    {
        ProjectileSpeedMultiplier *= 1f + percent / 100f;
    }

    public void IncreaseProjectileLifetime(float percent)
    {
        ProjectileLifetimeMultiplier *= 1f + percent / 100f;
    }

}

