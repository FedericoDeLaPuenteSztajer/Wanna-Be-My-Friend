using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 moveInput;

    [SerializeField] private float normalSpeed = 5f;
    private float sprintSpeed = 10f;
    private float actualSpeed = 0f;

    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (controls.Player.Sprint.IsPressed())
        {
            actualSpeed = sprintSpeed;
        }
        else
        {
            actualSpeed = normalSpeed;
        }

        rb.velocity = moveInput * actualSpeed;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    
}
