using System;
using UnityEngine;

public class Practice_Script : MonoBehaviour
{
    //Rigidbody rb;
    [SerializeField] string direction;
    [SerializeField] float speed; 

    void Awake()
    {
        //rb = GetComponent<Rigidbody>();   
    }

    void Start()
    {
        
    }

    void Update()
    {
        direction = "";

        if (Input.GetKey(KeyCode.W))
        {
            direction = "W";
        }

        else if (Input.GetKey(KeyCode.S))
        {
            direction = "S";
        }

        else if (Input.GetKey(KeyCode.A))
        {
            direction = "A";
        }

        else if (Input.GetKey(KeyCode.D))
        {
            direction = "D";
        }

        switch (direction)
        {
            case "W":
                transform.Translate(Vector3.forward * speed * Time.deltaTime);
                Debug.Log("Moving Forward");
                break;

            case "S":
                transform.Translate(Vector3.back * speed * Time.deltaTime);
                Debug.Log("Moving Backward");
                break;

            case "A":
                transform.Translate(Vector3.left * speed * Time.deltaTime);
                Debug.Log("Moving Left");
                break;

            case "D":
                transform.Translate(Vector3.right * speed * Time.deltaTime);
                Debug.Log("Moving Right");
                break;

            default:
                Debug.Log("No movement!");
                break;
        }
    }
}
