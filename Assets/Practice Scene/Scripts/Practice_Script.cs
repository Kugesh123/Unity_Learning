using UnityEngine;
using UnityEngine.InputSystem;

public class Practice_Script : MonoBehaviour
{
    Rigidbody rb;
    int progress = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        /* if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Renderer renderer = GetComponent<Renderer>();
            renderer.material.color = Color.red;

            PlayerMovement playerMovement = GetComponent<PlayerMovement>();
            playerMovement.speed = 30f;
        } */
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PowerUps"))
        {
            /* PlayerHealth health = GetComponent<PlayerHealth>();
            health.playerHealth += 20;
            Debug.Log(health.playerHealth);
            Destroy(collision.gameObject); */

            progress += 25;
            Debug.Log("Progress : " + progress + "%");    
        }
    }
}
