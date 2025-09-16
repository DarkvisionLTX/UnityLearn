using TMPro;
using UnityEngine;
using TMPro;

public class ScoreTracker : MonoBehaviour
{
    public TextMeshProUGUI score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score.text = ScoreKeeper.currentScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        score.text = ScoreKeeper.currentScore.ToString();
    }

    
}
