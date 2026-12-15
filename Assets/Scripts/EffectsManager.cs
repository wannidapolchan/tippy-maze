using UnityEngine;

public class EffectsManager : MonoBehaviour
{
    public GameObject fallEffect;
    public GameObject goalEffect;
    public GameObject jumpEffect;
    public float effectLifetime = 3f;

    Transform ball;

    void Start()
    {
        GameObject b = GameObject.FindWithTag("Player");
        if (b != null) ball = b.transform;
    }

    void OnEnable()
    {
        GameManager.OnRespawn += PlayFall;
        GameManager.OnLevelComplete += PlayGoal;
        GameManager.OnJump += PlayJump;
    }

    void OnDisable()
    {
        GameManager.OnRespawn -= PlayFall;
        GameManager.OnLevelComplete -= PlayGoal;
        GameManager.OnJump -= PlayJump;
    }

    void PlayFall() { SpawnAtBall(fallEffect); }
    void PlayGoal() { SpawnAtBall(goalEffect); }
    void PlayJump() { SpawnAtBall(jumpEffect); }

    void SpawnAtBall(GameObject effect)
    {
        if (effect == null || ball == null) return;
        GameObject fx = Instantiate(effect, ball.position, Quaternion.identity);
        Destroy(fx, effectLifetime);
    }
}
