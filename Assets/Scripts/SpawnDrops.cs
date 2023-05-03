using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnDrops : MonoBehaviour
{
    // Start is called before the first frame update
    public static SpawnDrops Instance;
    [SerializeField]
    private GameObject waterDrop;
    [SerializeField]
    private GameObject BottleDrop;
    [SerializeField]
    private GameObject RecycleDrop; 

    [SerializeField]
    private GameObject DropContainer;


    public float minSpawnDelay = 1f;
    public float maxSpawnDelay = 1.5f;
    public float maxSpawnDelayRoutine = 1.5f;
    public float maxSpawnBottleDelay = 1.5f;
    public float maxLifetime = 5f;
    public List<RectTransform> Clouds;

    static public bool stopSpawning = false;
    private void OnEnable()
    {
       InvokeRepeating("Spawn", 0f, maxSpawnDelay);
       InvokeRepeating("RecycleDropSpawn", 3.5f, 7f);
        StartCoroutine(spawnWay());
        StartCoroutine(spawnBottleWay());
    }
    void Start()
    {
        if(Instance != null) {
            Instance = this;
        }
    }

    public void Spawn()
    {
        if (stopSpawning == true)
        {
            stopSpawn();
            return;
        }
        int pos = Random.Range(0,  Clouds.Count);
        if (Clouds[pos].position.x<800 && Clouds[pos].position.x > -800)
        {
            Vector3 position = new Vector3(0, 0, 90);
            GameObject NewDrop = Instantiate(waterDrop, position, Quaternion.identity);
            NewDrop.GetComponent<WaterDrop>().spawnDrops = this; 
            NewDrop.transform.SetParent(Clouds[pos].transform);
            StartCoroutine(unParentChild(NewDrop));
        }
        else
        {
            Spawn();
        }
    }
    IEnumerator unParentChild(GameObject gb)
    {
        gb.transform.position = Vector3.zero; 
        gb.transform.localPosition = Vector3.zero;
        Vector3 vector = Vector3.zero;

        yield return new WaitForSeconds(.5f);
        if (gb != null)
            gb.transform.SetParent(null);
        if (gb != null)
             vector = gb.transform.localPosition;
        if (gb != null)
            gb.transform.localPosition = new Vector3(vector.x, vector.y, 90);
    }
    private void RecycleDropSpawn()
    {
        if (stopSpawning == true)
        {
            stopSpawn();
            return;
        }
        int pos = Random.Range(0,  Clouds.Count);
        if (Clouds[pos].position.x<800 && Clouds[pos].position.x > -800)
        {
            Vector3 position = new Vector3(Clouds[pos].position.x, 4, 0);
            GameObject NewDrop = Instantiate(RecycleDrop, position, Quaternion.identity);
        }
        else
        {
            RecycleDropSpawn();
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
    int posSpawn = 0;
    IEnumerator spawnWay()
    {
        
        while (!stopSpawning)
        {
            if (Clouds[posSpawn].position.x < 800 && Clouds[posSpawn].position.x > -800)
            {

                Vector3 position = new Vector3(0, 0, 90);
                GameObject NewDrop = Instantiate(waterDrop, position, Quaternion.identity);
                NewDrop.GetComponent<WaterDrop>().spawnDrops = this;
                NewDrop.GetComponent<Rigidbody2D>().gravityScale = Random.Range(.06f, .1f);
                NewDrop.transform.SetParent(Clouds[posSpawn].transform);
                StartCoroutine(unParentChild(NewDrop));
            }
            yield return new WaitForSeconds(StaticValues.spawnSpeed);
            posSpawn++;
            if (posSpawn==5)
            {
                posSpawn = 0;
            }
        }
    }
    IEnumerator spawnBottleWay()
    {
            yield return new WaitForSeconds(StaticValues.spawnSpeed+1f);

        while (!stopSpawning)
        {
            int pos = Random.Range(0, Clouds.Count);
            if (Clouds[pos].position.x < 800 && Clouds[pos].position.x > -800)
            {
                Vector3 position = new Vector3(Clouds[pos].position.x, 4, 0);
                GameObject newBottle = Instantiate(BottleDrop, position, Quaternion.identity);
            }
            yield return new WaitForSeconds(10f);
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
