using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Camera cam;

    [Header("Movement Speeds")]
    public float moveSpeed = 4f;

    [Header("Rotation Speeds")]
    public float rotationSpeed = 120f;      // Eskiden 720'ydi → çok fazlaydı!
    public float rotationSmooth = 18f;      // Eklenen yumuşatma

    [Header("Gravity")]
    public float gravity = -9.81f;

    [Header("Joystick Input")]
    public Vector2 joystickInput;           // Joystick'ten alınan ham input

    private CharacterController cc;
    private Animator anim;
    private float velY;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        if (!cam) cam = Camera.main;
    }

    public void SetJoystickInput(Vector2 input)
    {
        joystickInput = input;
    }

    void Update()
    {
        // 1️⃣ WASD kontrolü
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 2️⃣ Joystick varsa WASD kapanır
        if (joystickInput.sqrMagnitude > 0.01f)
        {
            h = joystickInput.x;
            v = joystickInput.y;
        }

        // 3️⃣ Kameraya göre yön
        Vector3 camF = cam.transform.forward; camF.y = 0;
        Vector3 camR = cam.transform.right; camR.y = 0;

        Vector3 move = (camF * v + camR * h).normalized;

        // 4️⃣ Yer çekimi
        if (cc.isGrounded && velY < 0)
            velY = -2f;

        velY += gravity * Time.deltaTime;

        // 5️⃣ Ultra-yumuşak dönüş
        if (move.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSmooth * Time.deltaTime
            );
        }

        // 6️⃣ Hareket
        Vector3 velocity = move * moveSpeed + Vector3.up * velY;
        cc.Move(velocity * Time.deltaTime);

        // 7️⃣ Animasyon
        anim?.SetFloat("Speed", new Vector3(cc.velocity.x, 0, cc.velocity.z).magnitude);
    }
}
