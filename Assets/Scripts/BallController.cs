using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Respawn")]
    public Transform spawnPoint;           // found by name if empty
    public float fallY = -5f;              // below this height = fell off

    [Header("Jump")]
    public float jumpSpeed = 5f;           // how high the ball jumps
    public float jumpForwardBoost = 1.5f;  // extra push in the direction the ball is rolling
    public float groundCheckDistance = 0.6f;
    public float coyoteTime = 0.15f;       // can still jump a moment after rolling off an edge
    public float jumpBufferTime = 0.15f;   // a press just before landing still counts

    Rigidbody rb;
    BoardTilt board;
    float lastGroundedTime = -10f;
    float lastJumpPressTime = -10f;
    float lastJumpTime = -10f;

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
        if (rb.isKinematic) return;                       // locked in the goal
        if (transform.position.y < fallY) { Fall(); return; }

        if (GameManager.Instance != null && GameManager.Instance.levelDone) return;
        if (Time.timeScale == 0f) return;                 // paused

        // remember the last time the ball was on the floor
        if (IsGrounded() && Time.time - lastJumpTime > 0.2f)
            lastGroundedTime = Time.time;

        bool jumpPressed =
            (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
        if (jumpPressed) lastJumpPressTime = Time.time;

        bool canJump = Time.time - lastGroundedTime <= coyoteTime;
        bool wantsJump = Time.time - lastJumpPressTime <= jumpBufferTime;

        if (canJump && wantsJump)
        {
            Vector3 v = rb.linearVelocity;
            Vector3 flat = new Vector3(v.x, 0f, v.z);

            v.y = jumpSpeed;                               // same jump height every time
            if (flat.magnitude > 0.2f)
                v += flat.normalized * jumpForwardBoost;   // carries the ball across the hole
            rb.linearVelocity = v;

            lastJumpTime = Time.time;
            lastGroundedTime = -10f;
            lastJumpPressTime = -10f;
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
        if (GameManager.Instance != null && GameManager.Instance.levelDone) return;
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
