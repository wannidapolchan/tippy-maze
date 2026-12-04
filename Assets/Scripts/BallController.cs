using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Respawn")]
    public Transform spawnPoint;           // found by name if empty
    public float fallY = -5f;              // below this height = fell off

    [Header("Jump")]
    public float jumpForce = 4f;
    public float groundCheckDistance = 0.6f;

    Rigidbody rb;
    BoardTilt board;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        board = FindAnyObjectByType<BoardTilt>();

        if (spawnPoint == null)
        {
            GameObject sp = GameObject.Find("SpawnPoint");
            if (sp != null) spawnPoint = sp.transform;
        }
        Respawn();
    }

    void Update()
    {
        if (transform.position.y < fallY) Fall();

        if (GameManager.Instance != null && GameManager.Instance.levelDone) return;
        if (Time.timeScale == 0f) return;   // paused

        bool jumpPressed =
            (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);

        if (jumpPressed && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            if (GameManager.Instance != null) GameManager.Instance.BallJumped();
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down,
            groundCheckDistance, ~0, QueryTriggerInteraction.Ignore);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hole") || other.CompareTag("Obstacle"))
            Fall();
        else if (other.CompareTag("Goal") && GameManager.Instance != null)
            GameManager.Instance.LevelComplete();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Obstacle")) Fall();
    }

    void Fall()
    {
        if (GameManager.Instance != null) GameManager.Instance.BallFell();
        Respawn();
    }

    public void Respawn()
    {
        if (board != null) board.ResetTilt();

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Vector3 pos = spawnPoint != null ? spawnPoint.position : new Vector3(0f, 1f, 0f);
        rb.position = pos;
        transform.position = pos;
    }
}