using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class RotateCannon : MonoBehaviour
{
    public Rigidbody cannonRb;



    void Start()
    {

    }


    void Update()
    {
        {
            RotateCannon();
        }



        void RotateCannon()
        {
            float rotate = 0f;
            float rotationSpeed = 20f;

            if (Keyboard.current.aKey.isPressed)
                rotate = -1f;

            if (Keyboard.current.dKey.isPressed)
                rotate = 1f;

            cannonRb.AddTorque(Vector3.up * rotate * rotationSpeed * Time.deltaTime);
        }
    }
}
