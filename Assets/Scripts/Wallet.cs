using TMPro;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    public static Wallet Instance;

    [SerializeField] private TextMeshProUGUI moneyText;

    private int _money;

    private void Awake()
    {
        Instance = this;
        UpdateText();
    }

    public void AddMoney(int amount)
    {
        _money += amount;
        UpdateText();
    }

    public bool TrySpend(int amount)
    {
        if (_money < amount) return false;

        _money -= amount;
        UpdateText();
        return true;
    }

    private void UpdateText()
    {
        moneyText.text = _money.ToString();
    }
}
