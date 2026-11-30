using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float runSpeed = 10f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float jumpForce = 5f;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private int vidas = 3;
    [SerializeField] Transform checkpoint;
    [SerializeField] Animator animator;
    [SerializeField] TextMeshProUGUI vidasText;

    private Rigidbody rb;
    private Vector3 moveInput;
    public bool isGrounded, isAlive = true;

    public static PlayerController instance;



    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        vidasText.text = "Vidas restantes: " + vidas;

        if (instance == null)
        {
            instance = this;
        }
    }

    private void Update()
    {
        if (!isAlive) return;
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        moveInput = forward * vertical + right * horizontal;
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        if (Input.GetKeyDown(KeyCode.X) && isGrounded)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0f;
            rb.linearVelocity = velocity;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        SetAnimations();
    }

    private void FixedUpdate()
    {
        if (!isAlive) return;
        CheckGrounded();
        Move();
    }
    private void SetAnimations()
    {
        if (isGrounded)
        {
            animator.SetBool("IsJumping", false);
            animator.SetFloat("Velocity", Mathf.Clamp01(rb.linearVelocity.magnitude));
        }
        else
        {
            animator.SetBool("IsJumping", true);
        }

    }

    private void Move()
    {
        Vector3 targetVelocity = Vector3.zero;
        if (Input.GetKey(KeyCode.Z)) // Si esta corriendo
        {
            targetVelocity = moveInput * runSpeed;
        }
        else
        {
            targetVelocity = moveInput * moveSpeed;
        }
        Vector3 velocity = rb.linearVelocity;
        rb.linearVelocity = new Vector3(targetVelocity.x, velocity.y, targetVelocity.z);

        rb.angularVelocity = Vector3.zero;
        if (moveInput.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveInput, Vector3.up);
            Quaternion newRotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

            rb.MoveRotation(newRotation);
        }
    }



    private void CheckGrounded()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask, QueryTriggerInteraction.Ignore);
        }
    }

    void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * .5f);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Objeto recolectado:" + other.gameObject.name);
        if (other.CompareTag("WorldLimit"))
        {
            // ScoreManager.instance.ReloadScene();
            vidas--;
            vidasText.text = "Vidas restantes: " + vidas;
            if (vidas <= 0)
            {
                ScoreManager.instance.GameOverScreen();
                isAlive = false;
            }
            rb.linearVelocity = Vector3.zero;
            transform.position = checkpoint.position;
        }
        if (other.CompareTag("Checkpoint"))
        {
            checkpoint = other.transform;
        }
        if (other.CompareTag("Coleccionable"))
        {
            ScoreManager.instance.ColeccionableNormal();
            other.gameObject.SetActive(false);
        }
        if (other.CompareTag("ItemEspecial"))
        {
            ScoreManager.instance.ColeccionableEspecial();
            other.gameObject.SetActive(false);
        }
        if (other.CompareTag("ItemTrampa"))
        {
            ScoreManager.instance.ColeccionableTrampa();
            other.gameObject.SetActive(false);
        }
        if (other.CompareTag("Time"))
        {
            ScoreManager.instance.AddTime();
            other.gameObject.SetActive(false);
        }

    }


}
