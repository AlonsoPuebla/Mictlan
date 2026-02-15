using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // jugador
    public Vector3 offset = new Vector3(1.5f, 2f, -4f); // sobre el hombro derecho
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        transform.LookAt(target.position + Vector3.up * 1.5f); // mirar al torso del jugador
    }
}
