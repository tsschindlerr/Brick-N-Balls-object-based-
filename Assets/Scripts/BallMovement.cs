using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public float force;
    
    
    
    private void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddRelativeForce(Vector3.forward * force, ForceMode.Impulse);
        }
    }
}