using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset;
    public float lookAheadDistance = 1.5f;

    private Vector3 lastPosition;

    void Start()
    {
        if (target != null)
        {
            lastPosition = target.position;
        }
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 movement = target.position - lastPosition;
        Vector3 lookAhead = movement.normalized * lookAheadDistance;

        Vector3 desiredPosition = target.position + offset + lookAhead;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);

        lastPosition = target.position;
    }
}