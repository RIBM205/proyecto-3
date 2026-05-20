using UnityEngine;

public class CarController2D : MonoBehaviour
{
    [Header("Car model")]
    public float wheelBase = 0.10f;
    public float maxSteerAngle = 25f;

    [Header("Speed")]
    public float maxSpeed = 2.0f;
    public float reverseMaxSpeed = 0.5f;
    public float acceleration = 3.0f;
    public float brakeForce = 5.0f;
    public float drag = 1.0f;

    [Header("Inputs")]
    public float speed;
    public float steerInput;
    public float throttleInput;
    public float brakeInput;

    private Vector2 rearAxlePosition;
    private bool initialized;

    private void Start()
    {
        ResetModelPosition();
    }

    private void Update()
    {
        if (!initialized)
            ResetModelPosition();

        float dt = Time.deltaTime;

        UpdateSpeed(dt);
        UpdateSteering(dt);
    }

    private void UpdateSpeed(float dt)
    {
        float accel = throttleInput * acceleration;
        float brake = brakeInput * brakeForce;
        float resistance = drag * speed;

        speed += (accel - brake - resistance) * dt;
        speed = Mathf.Clamp(speed, -reverseMaxSpeed, maxSpeed);
    }

    private void UpdateSteering(float dt)
    {
        float steerAngle = steerInput * maxSteerAngle;
        float steerRad = steerAngle * Mathf.Deg2Rad;

        if (Mathf.Abs(speed) > 0.01f)
        {
            float yawRate = speed / wheelBase * Mathf.Tan(steerRad);
            transform.Rotate(0f, 0f, -yawRate * Mathf.Rad2Deg * dt);
        }

        Vector2 forward = transform.up;

        rearAxlePosition += forward * speed * dt;

        Vector2 centerPosition = rearAxlePosition + forward * (wheelBase * 0.5f);
        transform.position = centerPosition;
    }

    public void SetInputs(float throttle, float brake, float steer)
    {
        throttleInput = Mathf.Clamp01(throttle);
        brakeInput = Mathf.Clamp01(brake);
        steerInput = Mathf.Clamp(steer, -1f, 1f);
    }

    public void ResetModelPosition()
    {
        rearAxlePosition = (Vector2)transform.position - (Vector2)transform.up * (wheelBase * 0.5f);
        initialized = true;
    }

    private void OnDrawGizmos()
    {
        Vector2 forward = transform.up;
        Vector2 center = transform.position;

        Vector2 rear = center - forward * (wheelBase * 0.5f);
        Vector2 front = center + forward * (wheelBase * 0.5f);

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(rear, 0.02f);

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(front, 0.02f);
    }
}