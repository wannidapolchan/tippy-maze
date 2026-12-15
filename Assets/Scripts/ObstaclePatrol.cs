using UnityEngine;

public class ObstaclePatrol : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(3f, 0f, 0f); // how far it moves from its start
    public float speed = 2f;
    public float waitTime = 0.5f; // pause at each end

    Vector3 startPos, endPos;
    bool goingToEnd = true;
    float waitTimer = 0f;

    void Start()
    {
        // local position, so it moves together with the tilting board
        startPos = transform.localPosition;
        endPos = startPos + moveOffset;
    }

    void Update()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Vector3 target = goingToEnd ? endPos : startPos;
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.localPosition, target) < 0.01f)
        {
            goingToEnd = !goingToEnd;
            waitTimer = waitTime;
        }
    }

    // shows a yellow line of the path when you click the obstacle
    void OnDrawGizmosSelected()
    {
        Vector3 end = transform.parent != null
            ? transform.parent.TransformPoint(transform.localPosition + moveOffset)
            : transform.position + moveOffset;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, end);
    }
}
