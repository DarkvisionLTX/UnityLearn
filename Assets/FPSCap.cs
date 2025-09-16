using UnityEngine;
using UnityEngine.SceneManagement;

public class FPSCap : MonoBehaviour
{
    public int targetFPS = 60; // Set your desired frame rate here

    void Awake()
    {
        if (FindObjectsOfType<FPSCap>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        QualitySettings.vSyncCount = 0; // Disable VSync to allow targetFrameRate to work
        Application.targetFrameRate = targetFPS;
    }
}