using UnityEngine;

public class MobileMovement : MonoBehaviour
{
    public CharacterController controller;
    public UIVirtualJoystick joystick;

    [Header("Movement")]
    public float speed = 3f;
    public float rotationSpeed = 10f;

    [Header("Camera")]
    public Transform cameraTransform;
    public bool invertX = false;
    public bool invertY = false;

    [Header("Gravity")]
    public float gravity = -9.81f;
    public float groundedGravity = -2f;

    [Header("Animator")]
    public Animator animator;                 // PlayerArmature üzerindeki Animator
    public string speedParam = "Speed";
    public string motionParam = "MotionSpeed";
    public string groundedParam = "Grounded";

    private Vector2 joy;
    private float verticalVelocity;

    void Awake()
    {
        if (!cameraTransform && Camera.main) cameraTransform = Camera.main.transform;
        if (!animator) animator = GetComponentInChildren<Animator>(); // PlayerArmature bulunur
    }

    void OnEnable() { if (joystick) joystick.joystickOutputEvent.AddListener(OnJoystick); }
    void OnDisable() { if (joystick) joystick.joystickOutputEvent.RemoveListener(OnJoystick); }
    void OnJoystick(Vector2 v) => joy = v;

    void Update()
    {
        if (!controller) return;

        // eksen
        float ix = invertX ? -joy.x : joy.x;
        float iy = invertY ? -joy.y : joy.y;

        // kamera yönüne göre hareket
        Vector3 move;
        if (cameraTransform)
        {
            Vector3 f = cameraTransform.forward; f.y = 0; f.Normalize();
            Vector3 r = cameraTransform.right; r.y = 0; r.Normalize();
            move = f * iy + r * ix;
        }
        else move = transform.forward * iy + transform.right * ix;

        float planarMag = move.magnitude;
        if (planarMag > 1e-4f) move.Normalize();

        // Yerçekimi
        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = groundedGravity;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * speed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        // Yönü çevir
        if (planarMag > 1e-4f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }

        // ---- ANIMATOR ----
        if (animator)
        {
            // hız (0..1 arası blend için)
            animator.SetFloat(speedParam, planarMag, 0.1f, Time.deltaTime);
            // bazı StarterAssets sürümlerinde kullanılıyor
            if (!string.IsNullOrEmpty(motionParam))
                animator.SetFloat(motionParam, 1f);
            if (!string.IsNullOrEmpty(groundedParam))
                animator.SetBool(groundedParam, controller.isGrounded);
        }
    }
}
