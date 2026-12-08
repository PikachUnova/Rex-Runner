using UnityEngine;

// Fades the sky through Day -> Sunset -> Night -> Sunrise -> Day, and matches the sun light to it.
// Sunset sits between day and night, sunrise between night and day.
public class DayNightCycle : MonoBehaviour
{
    [System.Serializable]
    public class Phase
    {
        public string name;
        public Texture skyTexture;
        public float holdSeconds = 30f;   // how long this sky stays fully shown
        public float exposure = 1f;
        public Color lightColor = Color.white;
        public float lightIntensity = 1f;
        public float sunElevation = 50f;  // light angle above the horizon
    }

    public Material blendSkyMaterial;     // uses the Skybox/PanoramicBlend shader
    public Light sun;
    public Phase[] phases;                // order: Day, Sunset, Night, Sunrise
    public float transitionSeconds = 12f; // fade time between two phases
    public float startTime = 0f;          // seconds into the cycle when the game starts
    [Range(0f, 1.5f)]
    public float ambientStrength = 0.65f; // 1 = full sky light (bright), lower = deeper shadows

    private Material skyInstance;
    private float time;
    private float ambientTimer;

    public float CycleLength
    {
        get { float t = 0f; foreach (var p in phases) t += p.holdSeconds + transitionSeconds; return t; }
    }

    void Start()
    {
        RenderSettings.ambientIntensity = ambientStrength;
        RenderSettings.reflectionIntensity = ambientStrength;
        skyInstance = new Material(blendSkyMaterial);   // keep the project asset untouched while playing
        RenderSettings.skybox = skyInstance;
        time = startTime;
        Apply(time);
        // The scene's saved sky lighting can be out of date. Refresh it right now so the
        // brightness does not jump a moment after the game starts.
        DynamicGI.UpdateEnvironment();
    }

    void Update()
    {
        if (RunnerGame.runnerGame != null && RunnerGame.runnerGame.isGameOver) return;

        RenderSettings.ambientIntensity = ambientStrength;   // lets you tune it live in Play mode
        RenderSettings.reflectionIntensity = ambientStrength;
        time = Mathf.Repeat(time + Time.deltaTime, CycleLength);
        Apply(time);

        ambientTimer += Time.deltaTime;
        if (ambientTimer > 0.25f) { ambientTimer = 0f; DynamicGI.UpdateEnvironment(); }
    }

    // Works out which two phases we are between and how far across the fade we are.
    public void Evaluate(float t, out int a, out int b, out float k)
    {
        t = Mathf.Repeat(t, CycleLength);
        for (int i = 0; i < phases.Length; i++)
        {
            if (t < phases[i].holdSeconds) { a = b = i; k = 0f; return; }
            t -= phases[i].holdSeconds;
            if (t < transitionSeconds)
            {
                a = i; b = (i + 1) % phases.Length;
                k = Mathf.SmoothStep(0f, 1f, t / transitionSeconds);
                return;
            }
            t -= transitionSeconds;
        }
        a = b = 0; k = 0f;
    }

    public void Apply(float t, Material target = null)
    {
        int a, b; float k;
        Evaluate(t, out a, out b, out k);
        Phase pa = phases[a], pb = phases[b];
        Material m = target != null ? target : (skyInstance != null ? skyInstance : blendSkyMaterial);
        m.SetTexture("_TexA", pa.skyTexture);
        m.SetTexture("_TexB", pb.skyTexture);
        m.SetFloat("_Blend", k);
        m.SetFloat("_Exposure", Mathf.Lerp(pa.exposure, pb.exposure, k));

        if (sun != null)
        {
            sun.color = Color.Lerp(pa.lightColor, pb.lightColor, k);
            sun.intensity = Mathf.Lerp(pa.lightIntensity, pb.lightIntensity, k);
            Vector3 e = sun.transform.eulerAngles;
            sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(pa.sunElevation, pb.sunElevation, k), e.y, 0f);
        }
    }
}
