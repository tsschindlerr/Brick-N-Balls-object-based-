using UnityEngine;
using UnityEngine.InputSystem;

public class LaunchBall : MonoBehaviour
{
    public GameObject ballPrefab;
    public GameObject player;
    public Transform spawner;
    public int shotsLeft;

    void Start()
    {

    }


    void Update()
    {
        Fire();
    }

    void Fire()
    {
        if (shotsLeft <= 0)
        {
            return;
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Instantiate(ballPrefab, spawner.transform.position, spawner.transform.rotation);
            shotsLeft -= 1;
        }

    }
}
