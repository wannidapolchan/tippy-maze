using UnityEngine;

public class Spinner : MonoBehaviour
{
    public float spinSpeed = 90f;    // degrees per second
    public float bobHeight = 0.15f;  // 0 = no up and down
    public float bobSpeed = 2f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);

        if (bobHeight > 0f)
        {
            float y = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.localPosition = startPos + Vector3.up * y;
        }
    }
}
