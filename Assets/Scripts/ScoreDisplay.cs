using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{  
    public TextMeshProUGUI scoreText;
 


    public void DisplayScore()
    {
        scoreText.text = GameManagerScript.score.ToString();
       
    }
}
