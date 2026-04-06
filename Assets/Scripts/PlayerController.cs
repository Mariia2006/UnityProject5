using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;
    private int currentHealth;
    private Transform cameraTransform;
    private Vector3 startPosition;

    public float maxSpeed = 5.0f;
    public float acceleration = 10.0f;
    public float jumpForce = 5.0f;
    public int maxHealth = 3;
    public TextMeshProUGUI countText;

    public AudioClip coinSound;
    public AudioClip damageSound;
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        startPosition = transform.position;

        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void OnEnable()
    {
        count = 0;
        SetCountText();
        currentHealth = maxHealth;

        if (rb != null)
        {
            transform.position = startPosition;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        FindObjectOfType<MainMenuController>().ResetHearts();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnJump()
    {
        if (Physics.Raycast(transform.position, Vector3.down, 0.6f))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        if (cameraTransform != null)
        {
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;

            cameraForward.y = 0f;
            cameraRight.y = 0f;
            cameraForward.Normalize();
            cameraRight.Normalize();

            Vector3 moveDirection = (cameraForward * movementY) + (cameraRight * movementX);
            Vector3 targetVelocity = moveDirection * maxSpeed;
            Vector3 velocityDifference = targetVelocity - rb.linearVelocity;
            velocityDifference.y = 0;

            rb.AddForce(velocityDifference * acceleration);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Collectible"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();

            if (coinSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(coinSound);
            }
        }
        else if (other.gameObject.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        if (currentHealth > 0)
        {
            currentHealth--;

            if (damageSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(damageSound);
            }

            FindObjectOfType<MainMenuController>().UpdateHeartsUI(currentHealth);

            if (currentHealth <= 0)
            {
                FindObjectOfType<MainMenuController>().ShowLoseMenu();
            }
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString() + "/19";
        if (count >= 19)
        {
            FindObjectOfType<MainMenuController>().ShowWinMenu();
        }
    }
}