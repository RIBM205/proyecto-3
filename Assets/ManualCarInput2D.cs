using UnityEngine;

public class ManualCarInput2D : MonoBehaviour
{
    public CarController2D car;

    private void Update()
    {
        float throttle = Input.GetKey(KeyCode.W) ? 1f : 0f;
        float brake = Input.GetKey(KeyCode.S) ? 1f : 0f;

        float steer = 0f;

        if (Input.GetKey(KeyCode.A))
            steer = -1f;

        if (Input.GetKey(KeyCode.D))
            steer = 1f;

        car.SetInputs(throttle, brake, steer);
    }
}