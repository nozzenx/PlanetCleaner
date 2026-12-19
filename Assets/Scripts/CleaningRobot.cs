using TMPro;
using UnityEngine;

public class CleaningRobot : MonoBehaviour
{
    [SerializeField] private RobotData data;

    [SerializeField] private float stopDistance = 2f;

    [SerializeField] private TextMeshPro capacityText;

    private CleanableObject _target;

    private int _coin;

    private int _usedSpace;

    private float _timer;

    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;
        UpdateCapacityText();
    }

    private void Update()
    {
        Worker();
    }

    private void LateUpdate()
    {
        Billboard();
    }

    private void Billboard()
    {
        capacityText.transform.rotation = _camera.transform.rotation;
    }

    private void UpdateCapacityText()
    {
        capacityText.text = _usedSpace + "/" + data.capacity;
    }

    private void Worker()
    {
        if (_usedSpace >= data.capacity)
        {
            Seller();
            return;
        }

        if (_target == null) _target = FindNearest();

        if (_target == null)
        {
            Seller();
            return;
        }

        Cleaner();
    }

    private void Cleaner()
    {
        if (!Mover(_target.transform.position)) return;

        CleanableData targetData = _target.Data;

        if (!_target.RobotClean(data.cleanPower)) return;

        _coin += targetData.coin;
        _usedSpace += targetData.space;
        _target = null;

        UpdateCapacityText();
    }

    private void Seller()
    {
        if (!Mover(Base.Instance.transform.position)) return;

        if (_coin <= 0)
        {
            Emptier();
            return;
        }

        _timer -= Time.deltaTime;

        if (_timer > 0) return;

        _timer = Base.Instance.DropInterval;

        int amount = Mathf.Min(Base.Instance.CoinPerDrop, _coin);

        _coin -= amount;
        Wallet.Instance.AddMoney(amount);
    }

    private void Emptier()
    {
        if (_usedSpace <= 0) return;

        _usedSpace = 0;
        UpdateCapacityText();
    }

    private bool Mover(Vector3 position)
    {
        position.y = transform.position.y;

        Vector3 direction = position - transform.position;

        if (direction.magnitude <= stopDistance) return true;

        transform.position = Vector3.MoveTowards(transform.position, position, data.moveSpeed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(direction);

        return false;
    }

    private CleanableObject FindNearest()
    {
        CleanableObject[] all = FindObjectsByType<CleanableObject>(FindObjectsSortMode.None);

        CleanableObject nearest = null;
        float best = Mathf.Infinity;

        foreach (CleanableObject item in all)
        {
            if (!item.IsFree) continue;

            float distance = (item.transform.position - transform.position).sqrMagnitude;

            if (distance >= best) continue;

            best = distance;
            nearest = item;
        }

        if (nearest != null) nearest.Claim(this);

        return nearest;
    }
}
