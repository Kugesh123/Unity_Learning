using UnityEngine;
using UnityEngine.InputSystem;

public class QuitGame : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("The game has been quit");

//#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
//#else
            Application.Quit();
//#endif
        }
    }
}