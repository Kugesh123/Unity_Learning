using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction movement;
    [SerializeField] InputAction rotation;
    [SerializeField] AudioClip engineAudio;

    Rigidbody rb;
    [SerializeField] float speed = 10f;
    [SerializeField] float rotationSpeed = 10f;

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
            rb.AddRelativeForce(Vector3.up * speed * Time.fixedDeltaTime);

            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(engineAudio);
            }
        }

        else
        {
            audioSource.Stop();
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
