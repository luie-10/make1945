using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpaw : MonoBehaviour
{
    
    public GameObject enemy;
    public float spawnTime = 10f;

    void Start()
    {
        InvokeRepeating("Spawn", spawnTime, spawnTime);
    }
    // Start is called before the first frame update
    void Spawn()
    {
        int Spawnwitchs = Random.Range(0, 3);
        float[] Spawnwitch = new float[Spawnwitchs];
        for (int i = 0; i< Spawnwitch.Length; i++)
        {
            Spawnwitch[i] = Random.Range(-0.85f, 0.85f);
        }
    for (int i = 0; i < Spawnwitch.Length; i++)
        {
            Instantiate(enemy, new Vector2(Spawnwitch[i], 6), this.transform.rotation);
            gameObject.tag = "Enemy";
        }
    }

    // Update is called once per frame
    void Update()
{

}
}
