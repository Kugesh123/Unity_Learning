using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        switch (collision.gameObject.tag)
        {
            case "StartPoint":
                //Debug.Log("You have comeback to the start point");
                break;

            case "FinishPoint":
                LoadNextScene();
                //Debug.Log("You have reached the Finish point");
                break;

            case "PowerUps":
                //Debug.Log("You have collected a power-up");
                break;

            default:
                //Debug.Log("You have collided with an object");
                ReloadScene();
                break;
        }

        void LoadNextScene()
        {
            //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            int nextScene = currentScene + 1;

            if (nextScene == SceneManager.sceneCountInBuildSettings)
            {
                nextScene = 0; // Loop back to the first scene if it's the last scene
            }

            SceneManager.LoadScene(nextScene);
        }

        void ReloadScene()
        {
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentScene);
        }
    }
}
