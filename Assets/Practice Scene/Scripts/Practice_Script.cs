using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Practice_Script : MonoBehaviour
{
    [SerializeField] int coins;
    //[SerializeField] int number2;

    void Start()
    {
        
    }

    void Update()
    {
        if (coins >= 100)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        else
        {
            Debug.Log(coins);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        
    }
}
