using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.VFX;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Image sprintUI;

    private Vector2 _moveInput;
    private InputAction _moveAction;
    private InputAction _sprintAction;
    
    [SerializeField] private float speed = 3f;
    [SerializeField] private float sprintMultiplier = 1.4f;
    [SerializeField] private int sprintMax;
    [SerializeField] private float sprintCost;
    private float sprintCurrent;

    [SerializeField] private float rotationSpeed = 720f;

    private void Awake()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        _moveAction = playerInput.actions["Move"];
        _sprintAction = playerInput.actions["Sprint"];
        sprintCurrent = sprintMax;
    }

    public void UpgradeSpeed(float amount)
    {
        speed += amount;
    }

    private void Update()
    {
        Mover();
        UpdateSprintValue();
        Rotator();
    }

    private void Mover()
    {
        _moveInput = _moveAction.ReadValue<Vector2>();
        Vector3 direction = new Vector3(_moveInput.x, 0f, _moveInput.y);
        bool isSprinting = _sprintAction.ReadValue<float>() > 0.1f && sprintCurrent > 0;

        PlayerAnimator.Instance.SetMove(direction.magnitude, isSprinting);

        if (isSprinting)
        {
            transform.Translate(direction * (speed * sprintMultiplier * Time.deltaTime), Space.World);
            sprintCurrent -= sprintCost * Time.deltaTime;
        }
        else transform.Translate(direction * (speed * Time.deltaTime), Space.World);
    }

    private void UpdateSprintValue()
    {
        sprintCurrent = Mathf.Clamp(sprintCurrent + sprintCost / 2 * Time.deltaTime, 0, sprintMax);
        sprintUI.fillAmount = Mathf.InverseLerp(0, sprintMax, sprintCurrent);
    }

    private void Rotator()
    {
        Vector3 direction = new Vector3(_moveInput.x, 0f, _moveInput.y);

        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, rotationSpeed * Time.deltaTime);
    }
}
