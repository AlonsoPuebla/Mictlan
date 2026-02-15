using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 720f; // grados por segundo

    [Header("Camara")]
    public Transform cameraTransform; // arrastra tu CameraRig aquí

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        MovePlayer();
        RotatePlayer();
    }

    void MovePlayer()
    {
        // Entradas teclado
        float horizontal = Input.GetAxis("Horizontal"); // A,D o Left stick X
        float vertical = Input.GetAxis("Vertical");     // W,S o Left stick Y

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            // Movemos relativo a la cámara
            Vector3 camForward = cameraTransform.forward;
            camForward.y = 0f;
            Vector3 camRight = cameraTransform.right;
            camRight.y = 0f;

            Vector3 moveDir = (camForward * direction.z + camRight * direction.x).normalized;
            rb.MovePosition(rb.position + moveDir * moveSpeed * Time.deltaTime);
        }
    }

    void RotatePlayer()
    {
        // Rotar jugador hacia dirección de movimiento
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            Vector3 camForward = cameraTransform.forward;
            camForward.y = 0f;
            Vector3 camRight = cameraTransform.right;
            camRight.y = 0f;

            Vector3 moveDir = (camForward * direction.z + camRight * direction.x).normalized;

            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            rb.rotation = Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}

