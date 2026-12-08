using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float currentSpeed;
    private float lifeTime;
    private float lifeSpan = 20f;
    private ScrollEnvironment scroll;

    void Start()
    {
        scroll = GetComponentInParent<ScrollEnvironment>();
    }


    void Update()
    {

        if (!RunnerGame.runnerGame.isGameOver)
        {
            // Follow the world's speed, so obstacles already on screen speed up too.
            if (scroll != null) currentSpeed = scroll.CurrentSpeed;

            transform.Translate(Vector3.back * currentSpeed * Time.deltaTime, Space.World);

            if (lifeTime >= lifeSpan)
            {
                Destroy(this.gameObject);
            }
            else
                lifeTime += Time.deltaTime;
        }

    }

}
