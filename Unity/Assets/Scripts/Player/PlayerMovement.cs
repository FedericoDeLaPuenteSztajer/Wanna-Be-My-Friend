using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.DefaultInputActions;

public class PlayerMovement : MonoBehaviour
{
    public PlayerSoundController playerSoundController;

    public GameManager gm;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    [SerializeField] private float normalSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;

    private float actualSpeed = 0f;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        actualSpeed = normalSpeed;
    }

    public void Update()
    {
        if (!gm.isLoading && !gm.isTalking)
        {
            rb.velocity = moveInput * actualSpeed;
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        if (!gm.isLoading)
        {
            //playerSoundController.playMovimiento(); -!-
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