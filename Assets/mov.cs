using System;
using UnityEngine;

public class mov : MonoBehaviour
{
    System.Random rand = new System.Random();
    public TMPro.TMP_Text text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (gameObject.name == "Pip")
        {
            transform.position = new Vector3(19, -8);
        }
        else
        {
            transform.position = new Vector3(19 + (float)(Char.GetNumericValue(gameObject.name[5]) * 7), -8);
        }
        transform.localScale = new Vector3(1, (float)(rand.NextDouble() * (1.5 - 0.7) + 0.7), 1);
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.frameCount % 30 == 0)
        {
            if (transform.position.x < -19)
            {
                transform.position = new Vector3(19, -8);
                transform.localScale = new Vector3(1,(float)(rand.NextDouble() * (1.5 - 0.7) + 0.7),1);
            }
            else
            { 
                transform.position = new Vector3(transform.position.x - 0.5F, -8); 

                if (transform.position.x == -0.5F)
                {
                    text.text = (int.Parse(text.text) + 1).ToString();
                }
            }
        }
    }
}
