using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float currentSpeed;
    private float lifeTime;
    private float lifeSpan = 20f;


    void Update()
    {

        if (!RunnerGame.runnerGame.isGameOver)
        {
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
