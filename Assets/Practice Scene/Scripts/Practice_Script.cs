using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Practice_Script : MonoBehaviour
{
    Rigidbody rb;
    PlayerMovement movement;
    float timer = 0f;
    bool speedIncreasing = false;
    //[SerializeField] float speed = 10f;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        movement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        //Debug.Log(Time.time);
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            //PlayerMovement movement = GetComponent<PlayerMovement>();
            movement.speed = 30;
            timer = 3f;
            speedIncreasing = true;
        }

        if (speedIncreasing)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                movement.speed = 10f;
                speedIncreasing = false;
            }
        }
    }

    /*void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            health -= 50;
            //Destroy(collision.gameObject);
            //Destroy(gameObject);
            Debug.Log("Player Health Reduced! : " + health);

            if (health <= 0)
            {
                Debug.Log("GAME OVER!");
            }
        }
    }*/
}
