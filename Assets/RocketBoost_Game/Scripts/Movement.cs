using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction movement;
    [SerializeField] InputAction rotation;
    [SerializeField] float engineSpeed = 10f;
    [SerializeField] float rotationSpeed = 10f;
    [SerializeField] AudioClip engineAudio;
    [SerializeField] ParticleSystem engineParticles;
    [SerializeField] ParticleSystem LeftEngineParticles;
    [SerializeField] ParticleSystem RightEngineParticles;

    Rigidbody rb;
    AudioSource audioSource;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        movement.Enable();
        rotation.Enable();
    }

    private void FixedUpdate()
    {
        MovementInput();
        RotationInput();
    }

    private void MovementInput()
    {
        if (movement.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * engineSpeed * Time.fixedDeltaTime);

            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(engineAudio);
            }

            if(!engineParticles.isPlaying)
            {
                engineParticles.Play();
            }
        }

        else
        {
            audioSource.Stop();
            engineParticles.Stop();
        }
    }

    private void RotationInput()
    {
        float rotationInput = rotation.ReadValue<float>();

        if (rotationInput < 0)
        {
            ApplyRotation(rotationSpeed);
        }

        else if (rotationInput > 0)
        {
            ApplyRotation(-rotationSpeed);
        }
    }

    private void ApplyRotation(float rotationFrame)
    {
        rb.freezeRotation = true; // freezing rotation so we can manually rotate
        transform.Rotate(Vector3.forward * rotationFrame * Time.fixedDeltaTime);
        rb.freezeRotation = false; // unfreezing rotation so the physics system can take over
    }
}
