using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    private Vector2 moveInput;
    private Rigidbody rb;
    private Animator animator;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(moveInput.y, 0f, -moveInput.x);

        if (movement != Vector3.zero)
        {
            // Поворот в сторону движения
            transform.rotation = Quaternion.LookRotation(movement);

            // Включаем анимацию бега
            animator.SetBool("IsRunning", true);
        }
        else
        {
            // Останавливаем анимацию бега
            animator.SetBool("IsRunning", false);
        }

        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Carrot"))
        {
            Destroy(other.gameObject);
        }
    }
}