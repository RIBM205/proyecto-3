using UnityEngine;

public class RaySensors2D : MonoBehaviour
{
    [Header("Sensor settings")]
    public float maxDistance = 3.0f;
    public LayerMask wallMask;

    [Header("Readings")]
    public float frontDistance;
    public float leftDistance;
    public float rightDistance;

    private void Update()
    {
        Vector2 origin = transform.position;

        frontDistance = CastRay(origin, transform.up);
        leftDistance = CastRay(origin, -transform.right);
        rightDistance = CastRay(origin, transform.right);
    }

    private float CastRay(Vector2 origin, Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(origin, direction, maxDistance, wallMask);

        if (hit.collider != null)
        {
            Debug.DrawRay(origin, direction * hit.distance, Color.red);
            return hit.distance;
        }

        Debug.DrawRay(origin, direction * maxDistance, Color.green);
        return maxDistance;
    }
}