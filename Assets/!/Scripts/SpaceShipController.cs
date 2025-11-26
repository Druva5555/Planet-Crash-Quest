//using UnityEngine;
//using UnityEngine.InputSystem;

//[RequireComponent(typeof(Rigidbody))]
//public class SpaceShipController : MonoBehaviour
//{
//    [Header("Movement Settings")]
//    public InputActionProperty moveInput;
//    public float moveSpeed = 5f;
//    public float tiltAmount = 25f;
//    public float rotationSpeed = 3f;
//    public float thrustForce = 10f; // Add a public thrust force variable

//    private Rigidbody rb;

//    void Start()
//    {
//        rb = GetComponent<Rigidbody>();
//        rb.useGravity = false;
//        rb.drag = 1f;

//        rb.constraints = RigidbodyConstraints.FreezePositionY |
//                         RigidbodyConstraints.FreezeRotationX |
//                         RigidbodyConstraints.FreezeRotationY |
//                         RigidbodyConstraints.FreezeRotationZ;
//    }

//    void FixedUpdate()
//    {
//        Vector2 input = moveInput.action.ReadValue<Vector2>();

//        float horizontal = input.x;
//        float vertical = input.y; // Use vertical input for thrust

//        Vector3 moveDir = new Vector3(horizontal, 0, 0);
//        rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);

//        // Thrust force forward (local z axis)
//        if (vertical > 0)
//        {
//            rb.AddForce(transform.forward * thrustForce * vertical, ForceMode.Force);
//        }

//        float tiltZ = -horizontal * tiltAmount;
//        float tiltX = vertical * tiltAmount;

//        Quaternion targetRotation = Quaternion.Euler(tiltX, 0, tiltZ);
//        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * rotationSpeed);
//    }
//}



//using UnityEngine;
//using UnityEngine.InputSystem;

//[RequireComponent(typeof(Rigidbody))]
//public class SpaceShipController : MonoBehaviour
//{
//    [Header("Movement Settings")]
//    public InputActionProperty moveInput;
//    public float moveSpeed = 5f;
//    public float tiltAmount = 25f;
//    public float rotationSpeed = 3f;
//    // 'thrustForce' was removed as we are only moving left/right

//    private Rigidbody rb;

//    void Start()
//    {
//        rb = GetComponent<Rigidbody>();
//        rb.useGravity = false;
//        rb.drag = 1f; // This drag helps the ship stop when you let go of the controls

//        // --- THIS IS THE FIX ---
//        // We still freeze Y-position and X/Y rotation,
//        // but we MUST allow Z-axis rotation (FreezeRotationZ is removed)
//        // so the ship can tilt (roll).
//        rb.constraints = RigidbodyConstraints.FreezePositionY |
//                         RigidbodyConstraints.FreezeRotationX |
//                         RigidbodyConstraints.FreezeRotationY;
//    }

//    void FixedUpdate()
//    {
//        // We only read the horizontal (left/right) value from the 2D input
//        float horizontal = moveInput.action.ReadValue<Vector2>().x;

//        // --- Left/Right Movement ---
//        // This moves the ship along the WORLD X-axis (left/right)
//        Vector3 moveDir = new Vector3(horizontal, 0, 0);
//        rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);

//        // --- Tilt Logic ---
//        // This calculates the Z-axis (roll) tilt based on horizontal input
//        float tiltZ = -horizontal * tiltAmount;

//        // We only want to tilt on the Z-axis
//        Quaternion targetRotation = Quaternion.Euler(0, 0, tiltZ);

//        // We smoothly Slerp (spherically interpolate) to the target tilt
//        // NOTE: Use Time.fixedDeltaTime in FixedUpdate, not Time.deltaTime
//        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.fixedDeltaTime * rotationSpeed);
//    }
//}


using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


[RequireComponent(typeof(Rigidbody))]
public class SpaceShipController : MonoBehaviour
{
    [Header("Movement Settings")]
    public InputActionProperty moveInput;
    public float moveSpeed = 5f;
    public float tiltAmount = 25f;
    public float rotationSpeed = 5f;

    [Header("Firing Settings")]
    public InputActionProperty fireInput;
    public GameObject bulletPrefab;
    public Transform spawnPointLeft;
    public Transform spawnPointMid1;
    public Transform spawnPointMid2;
    public Transform spawnPointRight;
    public float bulletFireSpeed = 20f;
    public float fireRate = 0.5f;

    public float currentTargetCount = 0f;
    public float requiredTarget = 10f;

    private Rigidbody rb;
    private float nextFireTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.drag = 1f;

        // Allow rotation for tilt!
        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotationX |   // We rotate manually
                         RigidbodyConstraints.FreezeRotationY |   // We rotate manually
                         RigidbodyConstraints.FreezeRotationZ;    // We rotate manually
    }

    void Update()
    {
        if (fireInput.action.ReadValue<float>() > 0.1f && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            FireBullets();
        }

        if(currentTargetCount >= requiredTarget)
        {
            SceneManager.LoadScene(0);
        }
    }

    void FixedUpdate()
    {
        Vector2 input = moveInput.action.ReadValue<Vector2>();
        float horizontal = input.x;
        float vertical = input.y;

        // --- MOVE LEFT/RIGHT ONLY ---
        Vector3 moveDir = new Vector3(horizontal, 0, 0);
        rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);

        // --- TILT UP/DOWN + LEFT/RIGHT ---
        float tiltZ = -horizontal * tiltAmount; // roll left/right
        float tiltX = vertical * tiltAmount;    // pitch up/down

        Quaternion targetRotation = Quaternion.Euler(tiltX, 0, tiltZ);
        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            Time.fixedDeltaTime * rotationSpeed
        );
    }

    public void IncreaseTargetCount()
    {
        currentTargetCount++;
    }

    void FireBullets()
    {
        GameObject bulletL = Instantiate(bulletPrefab, spawnPointLeft.position, spawnPointLeft.rotation);
        bulletL.GetComponent<Rigidbody>().velocity = spawnPointLeft.forward * bulletFireSpeed;

        GameObject bulletMid1 = Instantiate(bulletPrefab, spawnPointMid1.position, spawnPointMid1.rotation);
        bulletMid1.GetComponent<Rigidbody>().velocity = spawnPointMid1.forward * bulletFireSpeed;

        GameObject bulletMid2 = Instantiate(bulletPrefab, spawnPointMid2.position, spawnPointMid2.rotation);
        bulletMid2.GetComponent<Rigidbody>().velocity = spawnPointMid2.forward * bulletFireSpeed;

        GameObject bulletR = Instantiate(bulletPrefab, spawnPointRight.position, spawnPointRight.rotation);
        bulletR.GetComponent<Rigidbody>().velocity = spawnPointRight.forward * bulletFireSpeed;

        Destroy(bulletL, 5f);
        Destroy(bulletMid1, 5f);
        Destroy(bulletMid2, 5f);
        Destroy(bulletR, 5f);
    }
}
