using UnityEngine;


public class PillarTriggerScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreGain ScoreGain =
                GameObject.FindAnyObjectByType<ScoreGain>();

            ScoreGain.AddScore();

            Destroy(gameObject);
        }
    }
}
