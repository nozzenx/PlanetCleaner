using UnityEngine;

public class FlyingCoin : MonoBehaviour
{
    [SerializeField] private float speed = 12f;

    private Transform _target;

    private int _amount;

    public void Setup(Transform target, int amount)
    {
        _target = target;
        _amount = amount;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _target.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, _target.position) > 0.1f) return;

        Wallet.Instance.AddMoney(_amount);
        Destroy(gameObject);
    }
}
