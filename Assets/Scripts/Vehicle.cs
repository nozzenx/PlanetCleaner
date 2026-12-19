using UnityEngine;
using UnityEngine.InputSystem;

public class Vehicle : Interactable
{
    [SerializeField] private Transform seat;

    [SerializeField] private float turnSpeed = 480f;

    [SerializeField] private float speedBonus = 4f;

    [SerializeField] private float cleanPowerBonus = 10f;

    [SerializeField] private float rangeBonus = 2f;

    [SerializeField] private int spaceBonus = 20;

    private bool _isPlayerInside;

    private bool _isRiding;

    private Transform _player;

    private Vector3 _lastPosition;

    public override void OnEnterInteractionZone()
    {
        _isPlayerInside = true;
    }

    public override void OnExitInteractionZone()
    {
        _isPlayerInside = false;
    }

    private void Update()
    {
        CheckInput();
        Rotator();
        Follower();
    }

    private void CheckInput()
    {
        if (Keyboard.current == null) return;

        if (!Keyboard.current.eKey.wasPressedThisFrame) return;

        if (_isRiding)
        {
            Exit();
            return;
        }

        if (!_isPlayerInside) return;

        Enter();
    }

    private void Rotator()
    {
        if (!_isRiding) return;

        Vector3 direction = _player.position - _lastPosition;
        _lastPosition = _player.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.000001f) return;

        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
    }

    private void Follower()
    {
        if (!_isRiding) return;

        transform.position = _player.position - transform.rotation * seat.localPosition;
    }

    private void Enter()
    {
        _player = PlayerInteraction.Instance.transform.root;
        _player.position = _lastPosition;

        ApplyStats(1);

        _isRiding = true;
    }

    public void Exit()
    {
        if (!_isRiding) return;

        ApplyStats(-1);

        transform.position = _player.position + transform.right * 2f;

        _isRiding = false;
        _player = null;
    }

    private void ApplyStats(int sign)
    {
        PlayerMovement movement = _player.GetComponentInChildren<PlayerMovement>();

        movement.UpgradeSpeed(speedBonus * sign);
        PlayerInteraction.Instance.UpgradeCleanPower(cleanPowerBonus * sign);
        PlayerInteraction.Instance.UpgradeRange(rangeBonus * sign);
        Inventory.Instance.UpgradeTankSize(spaceBonus * sign);
    }
}
