using TMPro;
using UnityEngine;

public class UpgradePanel : MonoBehaviour
{
    public static UpgradePanel Instance;

    [SerializeField] private GameObject panel;

    [SerializeField] private PlayerMovement playerMovement;

    [SerializeField] private UpgradeSlot cleanPower;

    [SerializeField] private UpgradeSlot tankSize;

    [SerializeField] private UpgradeSlot movementSpeed;

    [SerializeField] private UpgradeSlot cleanRange;

    [SerializeField] private UpgradeSlot car;

    [SerializeField] private UpgradeSlot robot;

    [SerializeField] private CleaningRobot robotPrefab;

    [SerializeField] private Transform robotSpawnPoint;

    [SerializeField] private TextMeshProUGUI robotQuantityText;

    [SerializeField] private float cleanPowerAmount = 1f;

    [SerializeField] private int tankSizeAmount = 5;

    [SerializeField] private float movementSpeedAmount = 0.5f;

    [SerializeField] private float cleanRangeAmount = 0.5f;

    private bool _isCarBought;

    private int _robotCount;

    private void Awake()
    {
        Instance = this;

        cleanPower.button.onClick.AddListener(UpgradeCleanPower);
        tankSize.button.onClick.AddListener(UpgradeTankSize);
        movementSpeed.button.onClick.AddListener(UpgradeMovementSpeed);
        cleanRange.button.onClick.AddListener(UpgradeCleanRange);
        car.button.onClick.AddListener(BuyCar);
        robot.button.onClick.AddListener(BuyRobot);

        cleanPower.UpdateText();
        tankSize.UpdateText();
        movementSpeed.UpdateText();
        cleanRange.UpdateText();
        car.UpdateText();
        robot.UpdateText();
        UpdateRobotQuantity();

        Close();
    }

    public void Open()
    {
        panel.SetActive(true);
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    private void UpgradeCleanPower()
    {
        if (!cleanPower.TryBuy()) return;

        PlayerInteraction.Instance.UpgradeCleanPower(cleanPowerAmount);
    }

    private void UpgradeTankSize()
    {
        if (!tankSize.TryBuy()) return;

        Inventory.Instance.UpgradeTankSize(tankSizeAmount);
    }

    private void UpgradeMovementSpeed()
    {
        if (!movementSpeed.TryBuy()) return;

        playerMovement.UpgradeSpeed(movementSpeedAmount);
    }

    private void UpgradeCleanRange()
    {
        if (!cleanRange.TryBuy()) return;

        PlayerInteraction.Instance.UpgradeRange(cleanRangeAmount);
    }

    private void BuyCar()
    {
        if (_isCarBought)
        {
            CarSpawner.Instance.Spawn();
            return;
        }

        if (!car.TryBuy()) return;

        CarSpawner.Instance.Spawn();
        _isCarBought = true;
        car.costText.text = "Spawn";
    }

    private void BuyRobot()
    {
        if (!robot.TryBuy()) return;

        Instantiate(robotPrefab, robotSpawnPoint.position, robotSpawnPoint.rotation);

        _robotCount++;
        UpdateRobotQuantity();
    }

    private void UpdateRobotQuantity()
    {
        robotQuantityText.text = "x" + _robotCount;
    }
}
