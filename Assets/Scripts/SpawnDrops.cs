using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class SpawnDrops : MonoBehaviour
{
    // Start is called before the first frame update
    public static SpawnDrops Instance;
    [SerializeField]
    private GameObject waterDrop;
    [SerializeField]
    private GameObject BottleDrop; 

    [SerializeField]
    private GameObject DropContainer;


    public float minSpawnDelay = 1f;
    public float maxSpawnDelay = 1.5f;
    public float maxSpawnBottleDelay = 1.5f;
    public float maxLifetime = 5f;
    public List<RectTransform> Clouds;

    static public bool stopSpawning = false;
  //  private GameObject[] places;
    private void OnEnable()
    {
        // places = new GameObject[maxWaterPump - minWaterPump+1];
       InvokeRepeating("Spawn", 0f, maxSpawnDelay);
        StartCoroutine(spawnWay());
        StartCoroutine(spawnBottleWay());
    }

    private void OnDisable()
    {
       
    }
    void Start()
    {
        if(Instance != null) {
            Instance = this;
        }
    }

    // Update is called once per frame
    void Update()
    {
    }


  
    private void Spawn()
    {
        if (stopSpawning == true)
        {
            stopSpawn();
            return;
        }
        int pos = Random.Range(0,  Clouds.Count);
        print(pos);
        if (Clouds[pos].position.x<800 && Clouds[pos].position.x > -800)
        {
            Vector3 position = new Vector3(Clouds[pos].position.x, 4, 0);
            GameObject NewDrop = Instantiate(waterDrop, position, Quaternion.identity);
        }
        else
        {
            Spawn();
        }
    }
    private void BottleSpawn()
    {
        if (stopSpawning == true)
        {
            stopSpawn();
            return;
        }
        int pos = Random.Range(0, Clouds.Count);
        if (Clouds[pos].position.x < 800 && Clouds[pos].position.x > -800)
        {

            Vector3 position = new Vector3(Clouds[pos].position.x, 4, 0);
            GameObject newBottle = Instantiate(BottleDrop, position, Quaternion.identity);
        }
        else
        {
            BottleSpawn();
        }
    }

    IEnumerator spawnWay()
    {
        
        while (!stopSpawning)
        {
            int pos = Random.Range(0, Clouds.Count);
            print(pos);
            if (Clouds[pos].position.x < 800 && Clouds[pos].position.x > -800)
            {

                Vector3 position = new Vector3(Clouds[pos].position.x, 4, 0);
                GameObject NewDrop = Instantiate(waterDrop, position, Quaternion.identity);
            }
            yield return new WaitForSeconds(3f);
        }
    }
    IEnumerator spawnBottleWay()
    {
        
        while (!stopSpawning)
        {
            int pos = Random.Range(0, Clouds.Count);
            print(pos);
            if (Clouds[pos].position.x < 800 && Clouds[pos].position.x > -800)
            {
                Vector3 position = new Vector3(Clouds[pos].position.x, 4, 0);
                GameObject newBottle = Instantiate(BottleDrop, position, Quaternion.identity);
            }
            yield return new WaitForSeconds(6f);
        }
    }
   
    private  void stopSpawn()
    {
        if (stopSpawning == true)
        {
            
            CancelInvoke("Spawn");
            CancelInvoke("BottleSpawn");
            StopAllCoroutines();
        }
    }

    
}
