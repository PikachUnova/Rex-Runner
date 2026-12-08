using UnityEngine;

// Moves the ground textures and scenery toward Rex so it looks like he is running.
public class ScrollEnvironment : MonoBehaviour
{
    public float speed = 25f;            // starting speed
    public float maxSpeed = 200f;         // the game never goes faster than this
    public float secondsToMaxSpeed = 120f; // how long it takes to reach max speed
    public Renderer[] groundRenderers;   // track and grass
    public float textureTileLength = 10f;
    public float[] tileLengths;          // world length of one texture repeat, per renderer
    public Transform scenery;            // parent of trees and bushes
    public float backZ = -40f;           // objects behind this point wrap to the front
    public float loopLength = 600f;

    private float distance;
    private float elapsed;               // seconds played in this run

    // Rises steadily from speed to maxSpeed, then stays there (Lerp never goes past the end).
    public float CurrentSpeed => Mathf.Lerp(speed, maxSpeed, elapsed / Mathf.Max(secondsToMaxSpeed, 0.005f));
    private MaterialPropertyBlock block;

    void Update()
    {
        if (RunnerGame.runnerGame == null || RunnerGame.runnerGame.isGameOver) return;

        elapsed += Time.deltaTime;
        float step = CurrentSpeed * Time.deltaTime;
        distance += step;
        if (block == null) block = new MaterialPropertyBlock();

        for (int i = 0; i < groundRenderers.Length; i++)
        {
            float length = i < tileLengths.Length ? tileLengths[i] : textureTileLength;
            block.SetVector("_BaseMap_ST", new Vector4(1f, 1f, Mathf.Repeat(distance / length, 1f), 0f));
            groundRenderers[i].SetPropertyBlock(block);
        }

        foreach (Transform item in scenery)
        {
            Vector3 p = item.position;
            p.z -= step;
            if (p.z < backZ) p.z += loopLength;
            item.position = p;
        }
    }
}
