using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // 1. Deklarasi variabel di sini (agar bisa dipakai di mana saja dalam skrip)
    public float moveSpeed = 0.2f;
    public Rigidbody2D rb;
    public Animator animator; 
    Vector2 movement; 

    void Update()
    {
        // 2. Sekarang variabel ini baru bisa dikenali
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        animator.SetFloat("MoveX", movement.x);
        animator.SetFloat("MoveY", movement.y);
        animator.SetFloat("Speed", movement.sqrMagnitude);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}