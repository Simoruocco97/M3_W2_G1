using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] float speed = 4f;
    [SerializeField] float jumpForce = 5f;
    [SerializeField] Rigidbody2D rb;
    private bool IsJumping = false;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Vector2 velocity = rb.velocity;
        if (gameObject.name == "Player2")
        {
            velocity.x = Input.GetAxisRaw("HorizontalP2") * speed;
        }
        else
        {
            velocity.x = Input.GetAxisRaw("HorizontalP1") * speed;
        }
        if (gameObject.name == "Player")
        {
            if (Input.GetButtonDown("JumpP1") && !IsJumping)
            {
                velocity.y = jumpForce;
                IsJumping = true;
            }
        }
        else
        {
            if (Input.GetButtonDown("JumpP2") && !IsJumping)
            {
                velocity.y = jumpForce;
                IsJumping = true;
            }
        }
        rb.velocity = velocity;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            IsJumping = false;
        }
    }
}
