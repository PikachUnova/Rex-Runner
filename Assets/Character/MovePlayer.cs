using UnityEngine;
using UnityEngine.InputSystem;

public class MovePlayer : MonoBehaviour
{

    public float jumpForce = 5f;
    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.3f;
    public LayerMask groundMask;
    private Rigidbody rb;
    private bool isGrounded;

    private Animator animator;
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; 
        animator = GetComponent<Animator>();
        animator.Play("Run"); 
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if(RunnerGame.runnerGame.isGameOver) return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.Play("Jump"); 
            isGrounded = false;
        }

        if (isGrounded && animator.GetCurrentAnimatorStateInfo(0).IsName("Jump") && rb.linearVelocity.y < 0)
        {
            animator.Play("Land"); 
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
    }

    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Obstacle") && !RunnerGame.runnerGame.isGameOver)
        {
            animator.Play("KO"); 
            // knock the player back a bit
            rb.AddForce(Vector3.back * 20f, ForceMode.Impulse);
            RunnerGame.runnerGame.isGameOver = true;
            RunnerGame.runnerGame.GameOver();
        }
    }
}
