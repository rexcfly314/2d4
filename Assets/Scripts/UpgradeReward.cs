using UnityEngine;

public abstract class UpgradeReward : ScriptableObject
{
    [SerializeField] private string title;
    public string Title => title;
    public abstract string Description { get; }
    public abstract void Apply(PlayerUnit player, PlayerMovement movement);
}
