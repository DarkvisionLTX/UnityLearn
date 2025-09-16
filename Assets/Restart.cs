using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public ScoreKeeper scoreKeeper;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MyMethod()
    {
        //scoreKeeper.ResetScore();
        SceneManager.LoadScene(sceneName: "SampleScene");
        SceneManager.UnloadSceneAsync(sceneName: "Untitled");
    }
}
