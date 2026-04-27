using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

//basic wasd/arwk
//also grounded detec for non airjumps
//assign groundcheck and ground layer in inspector

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementSimple : MonoBehaviour
{

    //declaare rigidbody2d
    private Rigidbody2D rb;


    //movement vars
    [Header("Move")]
    public float moveSpeed = 7f;

    //jump var
    [Header("Jump")]
    public float jumpForce = 12f;

    //gc vars
    [Header("Ground Check")]
    public Transform groundCheck; //socks
    public float GroundCheckRadius = 0.1f;
    public LayerMask groundLayer; //set to ground layer in inspector

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    void Update()
    {
        //horizontal movement
        float inputX = Input.GetAxisRaw("Horizontal"); //-1, 0, oor 1
        rb.linearVelocity = new Vector2(inputX * moveSpeed, rb.linearVelocity.y);
        //jumping
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, GroundCheckRadius, groundLayer);
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    //draw small ground check circle in scene view
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, GroundCheckRadius);

    }
}





