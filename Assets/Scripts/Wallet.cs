using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Wallet : MonoBehaviour
{
    public static Wallet Instance;

    [SerializeField] private TextMeshProUGUI moneyText;

    [SerializeField] private int testMoney = 100;

    private int _money;

    private void Awake()
    {
        Instance = this;
        UpdateText();
    }

    private void Update()
    {
        TestMoney();
    }

    private void TestMoney()
    {
        if (Keyboard.current == null) return;

        if (!Keyboard.current.f2Key.wasPressedThisFrame) return;

        AddMoney(testMoney);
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
