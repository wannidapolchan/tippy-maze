using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [Header("Follow")]
    public Vector3 offset = new Vector3(0f, 9f, -6f);  // where the camera sits from the ball
    public float smoothSpeed = 5f;

    [Header("Start sweep")]
    public bool doSweep = true;
    public float sweepHeight = 20f;
    public float sweepTime = 3f;

    Transform ball;
    BoardTilt board;
    bool sweeping = false;

    void Start()
    {
        GameObject b = GameObject.FindWithTag("Player");
        if (b != null) ball = b.transform;
        board = FindAnyObjectByType<BoardTilt>();

        if (ball == null) return;
        if (doSweep) StartCoroutine(Sweep());
        else SnapToBall();
    }

    IEnumerator Sweep()
    {
        sweeping = true;
        if (board != null) board.canTilt = false;   // no tilting during the sweep

        Vector3 center = board != null ? board.transform.position : Vector3.zero;
        Vector3 startPos = center + new Vector3(0f, sweepHeight, -2f);
        transform.position = startPos;
        transform.LookAt(center);

        float t = 0f;
        while (t < 1f)
        {
            yield return null;
            if (SkipPressed()) break;

            t += Time.deltaTime / sweepTime;
            float smooth = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(startPos, ball.position + offset, smooth);
            transform.LookAt(Vector3.Lerp(center, ball.position, smooth));
        }

        SnapToBall();
        sweeping = false;
        if (board != null) board.canTilt = true;
    }

    bool SkipPressed()
    {
        return (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
               (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
    }

    void SnapToBall()
    {
        transform.position = ball.position + offset;
        transform.LookAt(ball.position);
    }

    void LateUpdate()
    {
        if (sweeping || ball == null) return;
        Vector3 desired = ball.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
        transform.LookAt(ball.position);
    }
}