using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{    public GameObject objectToSpawn;
    public float timeBetweenSpawns;
    public float maxDeviation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         if (timeBetweenSpawns > 0)
        {
            InvokeRepeating(nameof(Spawn), timeBetweenSpawns, timeBetweenSpawns);
        }
    }

    // Update is called once per frame
   public void Spawn()
    {
        float deviation = Random.Range(-maxDeviation, maxDeviation);
        var spawnPosition = transform.position + new Vector3(0, deviation);
        Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
    }
}
