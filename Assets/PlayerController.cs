using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody2D), typeof(AudioSource))]
public class PlayerController : NetworkBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 10f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Audio")]
    public AudioClip jumpSound;
    public AudioClip shootSound;

    private Rigidbody2D rb;
    private Animator anim;
    private AudioSource audioSource;

    private float moveInput;
    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // ONLY allow OWNER to control THIS player
        if (!IsOwner) return;

        HandleInput();
        HandleMovement();
        HandleAnimation();
    }

    void HandleInput()
    {
        moveInput = Input.GetAxis("Horizontal");

        //  JUMP (Keyboard + Controller A)
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Jump")) && IsGrounded())
            Jump();

        // SHOOT (Mouse + Controller Trigger)
        float trigger = Input.GetAxis("Fire1");

        if (Input.GetMouseButtonDown(0) || trigger > 0.5f)
            Shoot();
    }

    void HandleMovement()
    {
        rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);

        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);

        if (jumpSound != null)
            audioSource.PlayOneShot(jumpSound);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        ShootServerRpc();
    }

    [ServerRpc]
    void ShootServerRpc()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Bullet b = bullet.GetComponent<Bullet>();
        if (b != null)
        {
            b.owner = gameObject;

            Vector2 dir = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
            b.SetDirection(dir);
        }

        bullet.GetComponent<NetworkObject>().Spawn();

        PlayShootClientRpc();
    }

    [ClientRpc]
    void PlayShootClientRpc()
    {
        if (shootSound != null)
            audioSource.PlayOneShot(shootSound);
    }

    void HandleAnimation()
    {
        if (anim == null) return;

        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetBool("IsGrounded", IsGrounded());
    }

    bool IsGrounded()
    {
        return Mathf.Abs(rb.velocity.y) < 0.1f;
    }
}