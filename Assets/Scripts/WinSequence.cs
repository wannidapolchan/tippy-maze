using System.Collections;
using UnityEngine;

// Put this on the Managers prefab.
// When the ball drops in the goal: the ball stays in the hole, the camera flies to the goal
// and circles it, then the win screen opens.
public class WinSequence : MonoBehaviour
{
    [Header("Camera")]
    public float cameraMoveTime = 1.5f;
    public float cameraHeight = 4f;
    public float cameraDistance = 4f;
    public float orbitSpeed = 25f;            // degrees per second around the goal

    [Header("Timing")]
    public float delayBeforeWinScreen = 2.5f;

    [Header("Optional")]
    public GameObject celebrationEffect;      // leave empty if EffectsManager already plays FX_Goal
    public AudioClip celebrationSound;        // leave empty if SoundManager already plays the goal sound

    bool playing = false;

    void OnEnable() { GameManager.OnLevelComplete += StartWin; }
    void OnDisable() { GameManager.OnLevelComplete -= StartWin; }

    void StartWin()
    {
        if (playing) return;
        playing = true;
        StartCoroutine(PlayWin());
    }

    IEnumerator PlayWin()
    {
        GameObject ball = GameObject.FindWithTag("Player");
        GameObject goal = GameObject.FindWithTag("Goal");
        Camera cam = Camera.main;

        // 1. keep the ball in the goal hole
        if (ball != null)
        {
            Rigidbody rb = ball.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
        }

        Vector3 goalPos = Vector3.zero;
        if (goal != null) goalPos = goal.transform.position;
        else if (ball != null) goalPos = ball.transform.position;

        // 2. celebration effect and sound
        if (celebrationEffect != null)
            Instantiate(celebrationEffect, goalPos + Vector3.up * 0.5f, Quaternion.identity);
        if (celebrationSound != null)
            AudioSource.PlayClipAtPoint(celebrationSound, cam != null ? cam.transform.position : goalPos);

        // 3. camera flies to the goal and circles it
        if (cam != null)
        {
            StopCameraScripts(cam);
            StartCoroutine(MoveAndOrbitCamera(cam.transform, goalPos));
        }

        // 4. then open the win screen
        yield return new WaitForSecondsRealtime(delayBeforeWinScreen);
        if (GameManager.Instance != null) GameManager.Instance.ShowWinScreen();
    }

    // turn off the follow camera so it doesn't fight with the win camera
    void StopCameraScripts(Camera cam)
    {
        foreach (MonoBehaviour script in cam.GetComponentsInParent<MonoBehaviour>())
        {
            string n = script.GetType().Name;
            if (n == "CameraFollow" || n == "CinemachineBrain") script.enabled = false;
        }
    }

    IEnumerator MoveAndOrbitCamera(Transform cam, Vector3 goalPos)
    {
        Vector3 startPos = cam.position;
        Quaternion startRot = cam.rotation;

        Vector3 dir = cam.position - goalPos;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) dir = Vector3.back;
        Vector3 endPos = goalPos + dir.normalized * cameraDistance + Vector3.up * cameraHeight;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / cameraMoveTime;
            float s = Mathf.SmoothStep(0f, 1f, t);
            cam.position = Vector3.Lerp(startPos, endPos, s);
            cam.rotation = Quaternion.Slerp(startRot, Quaternion.LookRotation(goalPos - cam.position), s);
            yield return null;
        }

        while (true)
        {
            cam.RotateAround(goalPos, Vector3.up, orbitSpeed * Time.unscaledDeltaTime);
            cam.LookAt(goalPos);
            yield return null;
        }
    }
}