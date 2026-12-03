using UnityEngine;

[RequireComponent(typeof(WheelCollider))]
public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    [Header("Car Parameters")]
    [Range(0f, 1000f)] public float maxMotorTorque = 500f;
    [Range(0f, 360f)] public float maxSteerAngle = 30f;
    [Range(0f, 1000f)] public float brakeTorque = 300f;
    public float centerOfMassHeight = -0.5f;

    private Vector3 centerOfMass;
    private float currentSpeed;

    void Start()
    {
        centerOfMass = transform.position + new Vector3(0f, centerOfMassHeight, 0f);
        GetComponent<Rigidbody>().centerOfMass = centerOfMass;
    }

    void Update()
    {
        // Steering input (A/D or Left/Right arrows)
        float steerInput = Input.GetAxis("Horizontal");
        float steerAngle = steerInput * maxSteerAngle;

        frontLeftWheel.steerAngle = steerAngle;
        frontRightWheel.steerAngle = steerAngle;

        // Throttle/Break input (W/S or Up/Down arrows)
        float throttleInput = Input.GetAxis("Vertical");

        if (throttleInput > 0f)
        {
            // Accelerate
            frontLeftWheel.motorTorque = throttleInput * maxMotorTorque;
            frontRightWheel.motorTorque = throttleInput * maxMotorTorque;
            frontLeftWheel.brakeTorque = 0f;
            frontRightWheel.brakeTorque = 0f;
        }
        else if (throttleInput < 0f)
        {
            // Brake or Reverse
            frontLeftWheel.motorTorque = 0f;
            frontRightWheel.motorTorque = 0f;
            frontLeftWheel.brakeTorque = Mathf.Abs(throttleInput) * brakeTorque;
            frontRightWheel.brakeTorque = Mathf.Abs(throttleInput) * brakeTorque;
        }
        else
        {
            // No input - apply light braking to stop
            frontLeftWheel.motorTorque = 0f;
            frontRightWheel.motorTorque = 0f;
            frontLeftWheel.brakeTorque = brakeTorque * 0.1f;
            frontRightWheel.brakeTorque = brakeTorque * 0.1f;
        }

        // Handbrake (Spacebar)
        if (Input.GetKey(KeyCode.Space))
        {
            rearLeftWheel.brakeTorque = brakeTorque;
            rearRightWheel.brakeTorque = brakeTorque;
        }
        else
        {
            rearLeftWheel.brakeTorque = 0f;
            rearRightWheel.brakeTorque = 0f;
        }

        currentSpeed = frontLeftWheel.rpm * 360f / 60f;
    }
}
