using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float rotationSpeed = 12f;
    public float gravity = -20f;
    public float dashForce = 18f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 2f;
    public int maxDashCharges = 2;

    private int currentDashCharges;
    private float dashTimer;
    private float dashCooldownTimer;
    private bool isDashing;
    private Vector3 dashDirection;

    private CharacterController controller;
    private PlayerInput inputActions;
    private Vector2 moveInput;
    private float verticalVelocity;
    
    public float recoilDistance = 0.1f;
    public float recoilSpeed = 15f;

    [Header("Aim Settings")]
    public float aimRotationSpeed = 20f;

    private Vector2 mouseAimInput;
    private Vector2 gamepadAimInput;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.2f;
    public GameObject muzzleFlash;
    private CameraShake cameraShake;

    private float fireTimer;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputActions = new PlayerInput();
        currentDashCharges = maxDashCharges;
    }

    void Start()
    {
        cameraShake = Camera.main.GetComponent<CameraShake>();
        
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    void Update()
    {
        moveInput = inputActions.Gameplay.Move.ReadValue<Vector2>();
        mouseAimInput = inputActions.Gameplay.AimMouse.ReadValue<Vector2>();
        gamepadAimInput = inputActions.Gameplay.AimGamepad.ReadValue<Vector2>();

        Transform cameraTransform = Camera.main.transform;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = forward * moveInput.y + right * moveInput.x;

        // DASH INPUT
        if (inputActions.Gameplay.Dash.triggered && currentDashCharges > 0 && !isDashing)
        {
            StartDash(moveDirection);
        }

        // DASH MOVEMENT
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;

            controller.Move(dashDirection * dashForce * Time.deltaTime);

            if (dashTimer <= 0f)
            {
                isDashing = false;
            }

            return; // evita movimiento normal mientras dasha
        }

        // Cooldown recuperación de carga
        if (currentDashCharges < maxDashCharges)
        {
            dashCooldownTimer += Time.deltaTime;

            if (dashCooldownTimer >= dashCooldown)
            {
                currentDashCharges++;
                dashCooldownTimer = 0f;
            }
        }

        // GRAVEDAD
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalMove = moveDirection * moveSpeed;
        finalMove.y = verticalVelocity;

        controller.Move(finalMove * Time.deltaTime);

        HandleShooting();
        // ROTACIÓN
        HandleAiming();
    }

    void HandleShooting()
    {
        fireTimer -= Time.deltaTime;

        if (inputActions.Gameplay.Fire.IsPressed() && fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireCooldown;
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, transform.rotation);
        StartCoroutine(FlashEffect());
        

        if (cameraShake != null)
        {
            cameraShake.Shake(0.09f, 0.07f);
        }
        StartCoroutine(Recoil());
    }

    System.Collections.IEnumerator FlashEffect()
    {
        muzzleFlash.SetActive(true);
       yield return new WaitForSeconds(0.05f);
        muzzleFlash.SetActive(false);
    }

    void StartDash(Vector3 direction)
    {
        if (direction.magnitude < 0.1f)
        {
            direction = transform.forward;
        }

        isDashing = true;
        dashTimer = dashDuration;
        dashDirection = direction.normalized;

        currentDashCharges--;
        dashCooldownTimer = 0f;
    }
    void HandleAiming()
    {
        // 🎮 PRIORIDAD: GAMEPAD si el stick se mueve
        if (gamepadAimInput.magnitude > 0.2f)
        {
            Vector3 aimDirection = new Vector3(gamepadAimInput.x, 0f, gamepadAimInput.y);

            Quaternion targetRotation = Quaternion.LookRotation(aimDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                aimRotationSpeed * Time.deltaTime
            );

            return;
        }

        // 🖱 Si no hay stick, usar mouse
        Ray ray = Camera.main.ScreenPointToRay(mouseAimInput);
        Plane groundPlane = new Plane(Vector3.up, transform.position);

        if (groundPlane.Raycast(ray, out float rayDistance))
        {
            Vector3 hitPoint = ray.GetPoint(rayDistance);
            Vector3 direction = hitPoint - transform.position;
            direction.y = 0f;

            if (direction.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    aimRotationSpeed * Time.deltaTime
                );
            }
        }
    }

    System.Collections.IEnumerator Recoil()
    {
        Vector3 startPos = transform.localPosition;
        Vector3 recoilTarget = startPos - transform.forward * recoilDistance;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * recoilSpeed;
            transform.localPosition = Vector3.Lerp(startPos, recoilTarget, t);
            yield return null;
        }

        t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * recoilSpeed;
            transform.localPosition = Vector3.Lerp(recoilTarget, startPos, t);
            yield return null;
        }

        transform.localPosition = startPos;
    }

}
