using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float flySpeed = 5f;
    [SerializeField] private GameObject gameOverUI;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.up * flySpeed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameOverUI.SetActive(true);
        Time.timeScale = 0f;
        Destroy(gameObject);
    }
}