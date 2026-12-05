using UnityEngine;
using UnityEngine.UIElements;

public class PillarMovement : MonoBehaviour
{
  
    public int moveSpeed;
    
    void FixedUpdate()
    {
       Vector3 movement = Vector3.left * moveSpeed;
            transform.position += movement * Time.fixedDeltaTime;
    }
}
