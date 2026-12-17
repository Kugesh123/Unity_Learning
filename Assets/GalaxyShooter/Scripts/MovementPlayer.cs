using UnityEngine;
using UnityEngine.InputSystem;

public class MovementPlayer : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    Vector2 movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float xOffset = movement.x * speed * Time.deltaTime;
        transform.localPosition = new Vector3(transform.localPosition.x + xOffset, 0f, 0f);
    }

    public void OnMovement(InputValue value)
    {
        Debug.Log(value.Get<Vector2>());
        movement = value.Get<Vector2>();
    }
}
