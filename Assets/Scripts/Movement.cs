using UnityEngine;
using UnityEngine.InputSystem;
public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction Rotation;
    [SerializeField] float thruststrength;
    [SerializeField] float rotationstrength;
    [SerializeField] AudioClip MainEngineSound;
    [SerializeField] ParticleSystem MainEngineparticles;
    [SerializeField] ParticleSystem rightThrustEngine;
    [SerializeField] ParticleSystem leftThrustEngine;

    Rigidbody rb;
    AudioSource audioSource;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        thrust.Enable();
        Rotation.Enable();
    }

    private void FixedUpdate()
    {
        ProcessThrust();
        processRotation();
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }
    private void StartThrusting()
    {
        rb.AddRelativeForce(Vector3.up * thruststrength * Time.fixedDeltaTime);
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(MainEngineSound);
        }
        if (!MainEngineparticles.isPlaying)
            MainEngineparticles.Play();
    }

    private void StopThrusting()
    {
        audioSource.Stop();
        MainEngineparticles.Stop();
    }

    

    private void processRotation()
    {
        float rotationInput = Rotation.ReadValue<float>();
        if(rotationInput < 0)
        {
            RotationRight();

        }

        else if(rotationInput > 0)
        {
            RotationLeft();

        }
        else
        {
            StopRotation();
        }

    }

    private void RotationRight()
    {
        ApplyRotation(rotationstrength);
        if (!rightThrustEngine.isPlaying)
        {
            leftThrustEngine.Stop();
            rightThrustEngine.Play();
        }
    }

    private void RotationLeft()
    {
        ApplyRotation(-rotationstrength);
        if (!leftThrustEngine.isPlaying)
        {
            rightThrustEngine.Stop();
            leftThrustEngine.Play();
        }
    }

   
    private void StopRotation()
    {
        rightThrustEngine.Stop();
        leftThrustEngine.Stop();
    }

    private void ApplyRotation(float RotateThisFrame)
    {
        rb.freezeRotation = true; // freezing rotation so we can manually rotate without physics interference
        transform.Rotate(Vector3.forward * RotateThisFrame * Time.fixedDeltaTime);
        rb.freezeRotation = false; // unfreezing rotation so physics can take over
    }
}
