using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 _moveInput;
    private InputAction _moveAction;
    
    [SerializeField] private float speed = 3f;
    
    private void Awake()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        _moveAction = playerInput.actions["Move"];
    }

    public void UpgradeSpeed(float amount)
    {
        speed += amount;
    }

    private void Update()
    {
        Mover();
    }

    private void Mover()
    {
        _moveInput = _moveAction.ReadValue<Vector2>();
        Vector3 direction = new Vector3(_moveInput.x, 0f, _moveInput.y);
        transform.Translate(direction * (speed * Time.deltaTime), Space.World);
    }
}
