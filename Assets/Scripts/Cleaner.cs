using Unity.VisualScripting;
using UnityEngine;

public class Cleaner : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
         Destroy(other.gameObject);
    }
   
}
