using UnityEngine;

// Flaps the crow's wings until the game is over.
public class CrowFlap : MonoBehaviour
{
    public Transform leftWing;
    public Transform rightWing;
    public float flapSpeed = 12f;
    public float flapAngle = 22f;

    void Update()
    {
        if (RunnerGame.runnerGame != null && RunnerGame.runnerGame.isGameOver) return;

        float angle = Mathf.Sin(Time.time * flapSpeed) * flapAngle;
        leftWing.localRotation = Quaternion.Euler(0f, 0f, -angle);
        rightWing.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
