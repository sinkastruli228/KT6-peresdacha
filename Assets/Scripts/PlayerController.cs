using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 10f;

    Rigidbody2D rb;
    bool isGrounded;

    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundLayer;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        // Проверка земли
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);

        // Горизонтальное движение
        float input = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(input * moveSpeed, rb.linearVelocity.y);

        // Прыжок
        if (Input.GetButtonDown("Jump") && isGrounded)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        // Разворот спрайта
        if (input != 0)
            transform.localScale = new Vector3(Mathf.Sign(input), 1, 1);
    }
}
