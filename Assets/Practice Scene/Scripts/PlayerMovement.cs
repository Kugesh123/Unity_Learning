using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float xAxis = Input.GetAxis("Horizontal");
        float zAxis = Input.GetAxis("Vertical");

        transform.Translate(xAxis, 0f, zAxis * speed * Time.deltaTime);

                // OR //

        //Vector3 movement  = new Vector3(xAxis, 0f, zAxis);
        //rb.AddForce(movement * speed);
    }
}
