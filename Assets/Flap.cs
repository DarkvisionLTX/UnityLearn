using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class Flap : MonoBehaviour
{

    public Rigidbody2D myRigidbody;
    public CircleCollider2D circleCollider;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Time.frameCount % 1 == 0)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                myRigidbody.linearVelocityY += 1F;
            }
        }
        
            
    }

    /*private void OnTriggerEnter(Collider other)
    {
        gameObject.name = "hit";
    }*/

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameObject.name = "hit";
        SceneManager.LoadScene(sceneName: "Untitled");
        SceneManager.UnloadSceneAsync(sceneName: "SampleScene");
    }
}
