using UnityEngine;

public class Base : Interactable
{
    public static Base Instance;

    [SerializeField] private FlyingCoin coinPrefab;

    [SerializeField] private Transform coinTarget;

    [SerializeField] private float dropInterval = 0.15f;

    [SerializeField] private int coinPerDrop = 5;

    private bool _isPlayerInside;

    public float DropInterval => dropInterval;

    public int CoinPerDrop => coinPerDrop;

    private void Awake()
    {
        Instance = this;
    }

    private float _timer;

    public override void OnEnterInteractionZone()
    {
        _isPlayerInside = true;
        UpgradePanel.Instance.Open();
    }

    public override void OnExitInteractionZone()
    {
        _isPlayerInside = false;
        UpgradePanel.Instance.Close();
    }

    private void Update()
    {
        Sell();
    }

    private void Sell()
    {
        if (!_isPlayerInside) return;

        _timer -= Time.deltaTime;

        if (_timer > 0) return;

        _timer = dropInterval;

        int amount = Inventory.Instance.TakeCoin(coinPerDrop);

        if (amount <= 0) return;

        SpawnCoin(amount);
    }

    private void SpawnCoin(int amount)
    {
        FlyingCoin coin = Instantiate(coinPrefab, PlayerInteraction.Instance.transform.position, Quaternion.identity);
        coin.Setup(coinTarget, amount);
    }
}
