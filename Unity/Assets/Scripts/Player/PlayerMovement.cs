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
    private RenderCharacter renderCharacter;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (gm != null)
        {
            renderCharacter = gm.renderCharacter;
        }

        actualSpeed = normalSpeed;
    }

    public void Update()
    {
        if (gm == null || gm.isLoading || gm.isTalking)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        rb.velocity = moveInput * actualSpeed;

        UpdateFacingDirection();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        if (gm != null && !gm.isLoading)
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
        else if (context.canceled)
        {
            actualSpeed = normalSpeed;
        }
    }

    private void UpdateFacingDirection()
    {
        if (renderCharacter == null)
        {
            return;
        }

        if (moveInput.sqrMagnitude < 0.01f)
        {
            return;
        }

        CharacterDirection newDirection;

        if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
        {
            newDirection = moveInput.x < 0
                ? CharacterDirection.Left
                : CharacterDirection.Right;
        }
        else
        {
            newDirection = moveInput.y > 0
                ? CharacterDirection.Back
                : CharacterDirection.Front;
        }

        renderCharacter.ChangeDirection(newDirection);
    }
}