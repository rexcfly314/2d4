using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class LevelUpRewardController : MonoBehaviour
{
    [SerializeField] private PlayerExperience experience;
    [SerializeField] private PlayerUnit player;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private UpgradeReward[] rewards = new UpgradeReward[3];
    [SerializeField] private UpgradeRewardView view;

    private readonly Queue<int> pending = new();
    private bool paused;
    private bool accepting;
    private int reopenFrame;
    private float previousTimeScale;

    private void OnEnable()
    {
        if (experience == null || player == null || movement == null ||
            view == null || !view.IsConfigured || rewards == null ||
            rewards.Length != 3 || rewards[0] == null || rewards[1] == null ||
            rewards[2] == null || rewards[0] == rewards[1] ||
            rewards[0] == rewards[2] || rewards[1] == rewards[2])
        {
            Debug.LogError("三選一接線不完整，請檢查控制器與介面。", this);
            enabled = false;
            return;
        }
        view.Hide();
        experience.LevelUp += HandleLevelUp;
        view.Selected += SelectReward;
    }

    private void HandleLevelUp(int level)
    {
        pending.Enqueue(level);
        if (paused)
            return;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        paused = true;
        ShowNext();
    }

    private void Update()
    {
        if (paused && !accepting && pending.Count > 0 &&
            Time.frameCount >= reopenFrame)
            ShowNext();
    }

    private void ShowNext()
    {
        view.Show(pending.Peek(), rewards);
        accepting = true;
    }

    private void SelectReward(int index)
    {
        if (!accepting || pending.Count == 0 || index < 0 || index >= 3)
            return;

        accepting = false;
        view.Hide();
        int level = pending.Dequeue();
        rewards[index].Apply(player, movement);
        Debug.Log($"Lv.{level} 獎勵：{rewards[index].Description}", this);

        if (pending.Count == 0)
            RestoreTime();
        else
            reopenFrame = Time.frameCount + 1;
    }

    private void RestoreTime()
    {
        if (!paused)
            return;
        Time.timeScale = previousTimeScale;
        paused = false;
    }

    private void OnDisable()
    {
        if (experience != null)
            experience.LevelUp -= HandleLevelUp;
        if (view != null)
        {
            view.Selected -= SelectReward;
            view.Hide();
        }
        accepting = false;
        pending.Clear();
        RestoreTime();
    }

    [ContextMenu("課堂測試：連升兩級")]
    private void TestTwoLevels()
    {
        if (!Application.isPlaying || paused || !isActiveAndEnabled ||
            player == null || player.IsDead)
            return;
        long required = experience.RequiredExperience;
        long next = System.Math.Min((required * 11 + 9) / 10, int.MaxValue);
        long total = required - experience.CurrentExperience + next;
        if (total <= int.MaxValue)
            player.AddExperience((int)total);
    }
}
