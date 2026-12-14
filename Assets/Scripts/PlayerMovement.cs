using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private float moveSpeed = 3.25f;
    [HideInInspector] public bool canMove = true;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private PlayerInput playerInput;
    new private Rigidbody2D rigidbody;

    private void Awake()
    {
        //Set variables
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        playerInput = GetComponent<PlayerInput>();
        rigidbody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (canMove)
        {
            //Get input
            Vector2 moveInput = playerInput.actions["Movement"].ReadValue<Vector2>();
            Vector3 moveDirection = new Vector3(moveInput.x, moveInput.y, 0).normalized;

            //Apply movement
            rigidbody.MovePosition(transform.position + (moveDirection * moveSpeed * Time.deltaTime));

            //Set animation
            if (moveDirection.x > 0) { spriteRenderer.flipX = false; }
            else if (moveDirection.x < 0) { spriteRenderer.flipX = true; }
            animator.SetFloat("moveX", moveDirection.x);
            animator.SetFloat("moveY", moveDirection.y);
            if (moveDirection.x != 0 || moveDirection.y != 0) { animator.SetBool("isMoving", true); }
            else { animator.SetBool("isMoving", false); }
        }
    }

    public IEnumerator StopMovement(float timeToStop)
    {
        canMove = false;
        yield return new WaitForSeconds(timeToStop);
        canMove = true;
    }
}
