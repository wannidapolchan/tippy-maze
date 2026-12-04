using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BoardTilt : MonoBehaviour
{
    public float maxTiltAngle = 15f;   // how far the board can tilt
    public float tiltSpeed = 5f;       // how fast it tilts
    public bool canTilt = true;        // other scripts turn this off

    Rigidbody rb;
    Quaternion startRotation;
    float tiltX, tiltZ;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startRotation = transform.rotation;
    }

    void FixedUpdate()
    {
        Vector2 input = Vector2.zero;

        if (canTilt)
        {
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1;
            }
            if (Gamepad.current != null)
                input += Gamepad.current.leftStick.ReadValue();

            input = Vector2.ClampMagnitude(input, 1f);
        }

        // forward input tips the far side down, right input tips the right side down
        float targetX = input.y * maxTiltAngle;
        float targetZ = -input.x * maxTiltAngle;

        tiltX = Mathf.Lerp(tiltX, targetX, tiltSpeed * Time.fixedDeltaTime);
        tiltZ = Mathf.Lerp(tiltZ, targetZ, tiltSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(startRotation * Quaternion.Euler(tiltX, 0f, tiltZ));
    }

    public void ResetTilt()
    {
        tiltX = 0f;
        tiltZ = 0f;
        transform.rotation = startRotation;
        rb.rotation = startRotation;
    }
}