using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
public sealed class LevelUpRewardController : MonoBehaviour
{
    [Header("系統參照")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerUnit player;
    [SerializeField] private PlayerUpgradeStats upgradeStats;

    [Header("升級面板")]
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField, Tooltip("指定三張 Area_BonusCard 根物件上的卡片元件。")]
    private UpgradeRewardCard[] choiceCards = new UpgradeRewardCard[3];
    [SerializeField] private TMP_Text pendingCountText;

    [Header("獎勵池")]
    [SerializeField] private List<UpgradeReward> rewards = new();

    private readonly List<UpgradeReward> candidates = new();
    private readonly List<UpgradeReward> choices = new();
    private readonly UnityAction[] listeners = new UnityAction[3];
    private int pendingRewards;
    private bool pausedForReward;
    private bool choosing;
    private int reopenFrame;
    private float previousTimeScale = 1f;

    private void Start()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (player == null && gameManager != null) player = gameManager.GetPlayer();
        if (upgradeStats == null && player != null) upgradeStats = player.GetComponent<PlayerUpgradeStats>();

        if (gameManager == null || player == null || upgradeStats == null ||
            levelUpPanel == null || transform.IsChildOf(levelUpPanel.transform) || choiceCards == null || choiceCards.Length != 3)
        {
            Debug.LogError("升級介面缺少必要參照或三個選擇按鈕。", this);
            enabled = false;
            return;
        }

        var uniqueCards = new HashSet<UpgradeRewardCard>();
        for (int i = 0; i < choiceCards.Length; i++)
        {
            UpgradeRewardCard card = choiceCards[i];
            if (card == null || !uniqueCards.Add(card) || !card.IsConfigured)
            {
                Debug.LogError("三張獎勵卡片必須各自設定 Button、Img_Icon 與 Text_Effort。", this);
                enabled = false;
                return;
            }
        }

        for (int i = 0; i < choiceCards.Length; i++)
        {
            int index = i;
            listeners[i] = () => Choose(index);
            choiceCards[i].ChoiceButton.onClick.AddListener(listeners[i]);
        }
        levelUpPanel.SetActive(false);
        player.LevelChanged += HandleLevelChanged;
        player.Died += HandleGameOver;
    }

    private void OnDisable()
    {
        if (!pausedForReward) return;
        pendingRewards = 0;
        reopenFrame = 0;
        FinishRewards();
    }

    private void OnDestroy()
    {
        if (player != null) player.LevelChanged -= HandleLevelChanged;
        if (player != null) player.Died -= HandleGameOver;
        if (choiceCards != null)
        {
            for (int i = 0; i < Mathf.Min(choiceCards.Length, listeners.Length); i++)
            {
                if (choiceCards[i] != null && choiceCards[i].ChoiceButton != null && listeners[i] != null)
                    choiceCards[i].ChoiceButton.onClick.RemoveListener(listeners[i]);
            }
        }
        if (pausedForReward)
            Time.timeScale = previousTimeScale;
    }

    private void HandleLevelChanged(int level)
    {
        if (!isActiveAndEnabled || player.IsDead) return;
        pendingRewards++;
        UpdatePendingCount();
        if (pausedForReward) return;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        pausedForReward = true;
        ShowChoices();
    }

    private void ShowChoices()
    {
        candidates.Clear();
        choices.Clear();
        foreach (UpgradeReward reward in rewards)
        {
            if (reward != null && reward.CanApply(upgradeStats) && !candidates.Contains(reward))
                candidates.Add(reward);
        }

        if (candidates.Count == 0)
        {
            Debug.LogWarning("獎勵池沒有可用選項，本次剩餘升級獎勵略過。", this);
            pendingRewards = 0;
            FinishRewards();
            return;
        }

        int count = Mathf.Min(choiceCards.Length, candidates.Count);
        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, candidates.Count);
            choices.Add(candidates[index]);
            candidates.RemoveAt(index);
        }

        for (int i = 0; i < choiceCards.Length; i++)
        {
            bool visible = i < choices.Count;
            UpgradeRewardCard card = choiceCards[i];
            card.Bind(visible ? choices[i] : null);
            card.gameObject.SetActive(visible);
        }
        levelUpPanel.SetActive(true);
    }

    private void Choose(int index)
    {
        if (!isActiveAndEnabled || !pausedForReward || choosing || pendingRewards <= 0 || reopenFrame != 0 ||
            player == null || player.IsDead ||
            index < 0 || index >= choices.Count) return;

        choosing = true;
        try
        {
            UpgradeReward reward = choices[index];
            if (!reward.TryApply(upgradeStats))
            {
                Debug.LogWarning($"獎勵無法套用：{reward.Title}，重新抽取。", this);
                ShowChoices();
                return;
            }

            Debug.Log($"已取得升級獎勵：{reward.Title}。", this);
            if (player.IsDead) return;
            pendingRewards--;
            UpdatePendingCount();
            if (pendingRewards > 0)
            {
                levelUpPanel.SetActive(false);
                reopenFrame = Time.frameCount + 1;
            }
            else FinishRewards();
        }
        finally
        {
            choosing = false;
        }
    }

    private void Update()
    {
        if (reopenFrame == 0 || Time.frameCount < reopenFrame) return;
        reopenFrame = 0;
        if (pausedForReward && pendingRewards > 0) ShowChoices();
    }

    private void FinishRewards()
    {
        levelUpPanel.SetActive(false);
        pausedForReward = false;
        UpdatePendingCount();
        Time.timeScale = previousTimeScale;
    }

    private void HandleGameOver(PlayerUnit deadPlayer)
    {
        pendingRewards = 0;
        if (pausedForReward) Time.timeScale = previousTimeScale;
        pausedForReward = false;
        reopenFrame = 0;
        choices.Clear();
        levelUpPanel.SetActive(false);
        UpdatePendingCount();
    }

    [ContextMenu("課堂測試：連升兩級")]
    private void TestTwoLevels()
    {
        if (!Application.isPlaying || pausedForReward || player == null || player.IsDead) return;
        var experience = player.GetComponent<PlayerExperience>();
        if (experience == null) return;
        long required = experience.RequiredExperience;
        long next = System.Math.Min((required * 11 + 9) / 10, int.MaxValue);
        long total = required - experience.CurrentExperience + next;
        if (total <= int.MaxValue) player.AddExperience((int)total);
    }

    private void UpdatePendingCount()
    {
        if (pendingCountText != null) pendingCountText.text = $"剩餘升級選擇：{pendingRewards}";
    }
}

