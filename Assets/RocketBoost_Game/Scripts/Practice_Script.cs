using UnityEngine;

public class Practice_Script : MonoBehaviour
{
    Renderer rendererMaterial;

    private void Start()
    {
        rendererMaterial = gameObject.GetComponent<Renderer>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Hit"))
        {
            Debug.Log("Danger! detected");

            //Renderer rendererMaterial = gameObject.GetComponent<Renderer>();
            rendererMaterial.material.color = Color.red;
        }

        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Safe! objects detected");
            //Renderer rendererMaterial = gameObject.GetComponent<Renderer>();
            rendererMaterial.material.color = Color.green;
        }
    }
}
