using UnityEngine;
using TMPro;

public class ScoreGain : MonoBehaviour
{
       [SerializeField] private TMP_Text scoreText;

    private int score = 0;

    public void AddScore()
    {
        score++;
        scoreText.text = score.ToString();

    }
}
