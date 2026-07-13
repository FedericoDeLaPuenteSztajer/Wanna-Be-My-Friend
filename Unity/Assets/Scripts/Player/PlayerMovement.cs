using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.DefaultInputActions;

public class PlayerMovement : MonoBehaviour
{
    public PlayerSoundController playerSoundController;
    
    public GameManager gameManagerReference;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    [SerializeField] private float normalSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    private float actualSpeed = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        actualSpeed = normalSpeed;
    }

    void Update()
    {
        if (!gameManagerReference.isLoading) {
            rb.velocity = moveInput * actualSpeed;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!gameManagerReference.isLoading)
        {
            moveInput = context.ReadValue<Vector2>();
            playerSoundController.playMovimiento();
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            actualSpeed = sprintSpeed;
        }
        else
        {
            actualSpeed = normalSpeed;
        }
    }


}