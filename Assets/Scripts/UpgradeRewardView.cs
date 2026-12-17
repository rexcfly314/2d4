using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class UpgradeRewardView : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text heading;
    [SerializeField] private Button[] buttons = new Button[3];
    [SerializeField] private TMP_Text[] labels = new TMP_Text[3];

    public event Action<int> Selected;
    public bool IsConfigured => panel != null && panel != gameObject &&
        !transform.IsChildOf(panel.transform) && heading != null &&
        buttons != null && buttons.Length == 3 && labels != null &&
        labels.Length == 3 && buttons[0] != null && buttons[1] != null &&
        buttons[2] != null && labels[0] != null && labels[1] != null &&
        labels[2] != null && buttons[0] != buttons[1] &&
        buttons[0] != buttons[2] && buttons[1] != buttons[2];

    private void OnEnable()
    {
        if (!IsConfigured)
            return;
        buttons[0].onClick.AddListener(ChooseFirst);
        buttons[1].onClick.AddListener(ChooseSecond);
        buttons[2].onClick.AddListener(ChooseThird);
    }

    private void OnDisable()
    {
        if (!IsConfigured)
            return;
        buttons[0].onClick.RemoveListener(ChooseFirst);
        buttons[1].onClick.RemoveListener(ChooseSecond);
        buttons[2].onClick.RemoveListener(ChooseThird);
    }

    public void Show(int level, UpgradeReward[] rewards)
    {
        heading.text = $"Lv.{level} 選擇一項獎勵";
        for (int i = 0; i < 3; i++)
        {
            labels[i].text = rewards[i].Title + "\n" + rewards[i].Description;
            buttons[i].interactable = true;
        }
        panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    private void ChooseFirst() => Selected?.Invoke(0);
    private void ChooseSecond() => Selected?.Invoke(1);
    private void ChooseThird() => Selected?.Invoke(2);
}
