using UnityEngine;
using UnityEngine.SceneManagement;

public class Brick : MonoBehaviour
{
    public int lives;
    private int score;
    void Start()
    {
        score = 0;
    }


    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            score += 1;
            lives -= 1;
            if (lives <= 0)
            {
                Destroy(gameObject);
            }
            Debug.Log("Score: " + score);
        }
    }
}

