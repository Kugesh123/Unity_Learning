using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float reloadSeconds = 2f;
    [SerializeField] float delaySeconds = 3f;
    [SerializeField] AudioClip damageAudio;
    [SerializeField] AudioClip successAudio;
    [SerializeField] ParticleSystem damageParticles;
    [SerializeField] ParticleSystem successParticles;

    [SerializeField] InputAction keyButton;

    AudioSource audioSource;

    bool isControllable = true;
    bool isCollidable = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        RespondToDebugKeys();
    }

    void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.isPressed)
        {
            LoadNextScene();
        }

        else if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isControllable || !isCollidable) {return;}

        switch (collision.gameObject.tag)
        {
            case "StartPoint":
                break;

            case "FinishPoint":
                DelayNextScene();
                break;

            case "PowerUps":
                break;

            default:
                StartCrashSequence();
                break;
        }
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

    void StartCrashSequence()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(damageAudio);
        damageParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadScene", reloadSeconds);

    }

    void DelayNextScene()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(successAudio);
        successParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextScene", delaySeconds);
    } 
}
