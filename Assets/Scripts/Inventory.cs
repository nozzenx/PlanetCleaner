using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    [SerializeField] private Image fillImage;

    [SerializeField] private int maxSpace = 10;

    private int _coin;

    private int _usedSpace;

    private void Awake()
    {
        Instance = this;
        UpdateFill();
    }

    public void Add(CleanableData data)
    {
        _coin += data.coin;
        _usedSpace += data.space;
        UpdateFill();
    }

    public void UpgradeTankSize(int amount)
    {
        maxSpace += amount;
        UpdateFill();
    }

    public bool HasSpace(int space)
    {
        return _usedSpace + space <= maxSpace;
    }

    public int TakeCoin(int amount)
    {
        if (_coin <= 0) return 0;

        int taken = Mathf.Min(amount, _coin);
        int space = Mathf.RoundToInt((float)_usedSpace * taken / _coin);

        _coin -= taken;
        _usedSpace -= space;

        if (_coin <= 0) _usedSpace = 0;

        UpdateFill();
        return taken;
    }

    private void UpdateFill()
    {
        fillImage.fillAmount = (float)_usedSpace / maxSpace;
    }
}
