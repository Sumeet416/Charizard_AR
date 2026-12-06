using UnityEngine;

public class CharizardController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private FixedJoystick fixedJoystick;
    private Rigidbody rigidBody;
    private Animator animationController;
    private bool isFlying = false;

    private void Awake()
    {
        // Awake is safer for component caching on prefabs
        rigidBody = GetComponent<Rigidbody>();
        animationController = GetComponent<Animator>();
    }

    private void Start()
    {
        // Joysticks in UI canvases should be resolved at Start
        if (fixedJoystick == null)
        {
            fixedJoystick = FindFirstObjectByType<FixedJoystick>();
        }
    }

    private void FixedUpdate()
    {
        if (fixedJoystick == null) return;

        float xVal = fixedJoystick.Horizontal;
        float yVal = fixedJoystick.Vertical;

        Vector3 movement = new Vector3(xVal, 0f, yVal);

        // Use .velocity for Unity 2022 and older; .linearVelocity for Unity 6+
        rigidBody.linearVelocity = movement * speed;

        // Check if there is any joystick input
        if (movement.sqrMagnitude > 0.001f)
        {
            float targetAngle = Mathf.Atan2(xVal, yVal) * Mathf.Rad2Deg;
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, targetAngle, transform.eulerAngles.z);

            if (!isFlying)
            {
                animationController.SetBool("flyParam", true);
                isFlying = true;
            }
        }
        else
        {
            if (isFlying)
            {
                animationController.SetBool("flyParam", false);
                isFlying = false;
            }
        }
    }
}