using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class UpgradeSlot
{
    public Button button;

    public TextMeshProUGUI costText;

    public int cost = 10;

    public int costIncrease = 5;

    public bool TryBuy()
    {
        if (!Wallet.Instance.TrySpend(cost)) return false;

        cost += costIncrease;
        UpdateText();
        return true;
    }

    public void UpdateText()
    {
        costText.text = cost.ToString();
    }
}
