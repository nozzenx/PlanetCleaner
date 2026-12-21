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
        sprintCurrent += sprintCost / 2 * Time.deltaTime;
        sprintUI.fillAmount = Mathf.InverseLerp(0, sprintMax, sprintCurrent);
    }

    private void Mover()
    {
        _moveInput = _moveAction.ReadValue<Vector2>();
        Vector3 direction = new Vector3(_moveInput.x, 0f, _moveInput.y);
        if (_sprintAction.ReadValue<float>() > 0.1f && sprintCurrent > 0)
        {
            transform.Translate(direction * (speed * sprintMultiplier * Time.deltaTime), Space.World);
            sprintCurrent -= sprintCost * Time.deltaTime;
        }
        else transform.Translate(direction * (speed * Time.deltaTime), Space.World);
    }
}
