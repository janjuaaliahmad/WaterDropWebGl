using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    List<Rigidbody2D> drops= new List<Rigidbody2D>();

    public float minSpawnDelay = 1f;
    public float maxSpawnDelay = 1.5f;
    public float maxSpawnDelayRoutine = 1.5f;
    public float maxSpawnBottleDelay = 1.5f;
    public float maxLifetime = 5f;
    public List<RectTransform> Clouds;
    public Transform CloudParent;
    static public bool stopSpawning = false;
    private void OnEnable()
    {
        InvokeRepeating("Spawn", 0f, 1.5f);
        InvokeRepeating("RecycleDropSpawn", 3.7f, 5f);
        StartCoroutine(spawnWay());
        StartCoroutine(spawnBottleWay());
    }
    void Start()
    {
        if (Instance != null) {
            Instance = this;
        }
    }
    private void Update()
    {
        if(screenCanvasSetter.Instance && screenCanvasSetter.Instance.isLand)
        {
            CloudParent.localPosition = new Vector3(0f, 510f, 0f);
            //RectTransform parentRectTransform = rectTransform.parent.GetComponent<RectTransform>();

            //// Set the anchored position to the top
            //rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, parentRectTransform.sizeDelta.y / 2f);

        }
        else if(screenCanvasSetter.Instance && !screenCanvasSetter.Instance.isLand)
        {
            CloudParent.localPosition = new Vector3(0f, 550f, 0f);
        }
    }
    int TempPos = 0;
    public void Spawn()
    {

        if (stopSpawning == true)
        {
            stopSpawn();
            return;
        }
        int pos = Random.Range(0, Clouds.Count);
        print(TempPos + "  is strt " + pos + "  spawn pos is " + posSpawn);

        if (pos == TempPos || pos == posSpawn)
        {
            if (pos != 0 && pos % 4 == 0)
            {
                pos -= 2;

            }
            else if (pos == 0)
            {
                pos = 0 + Random.Range(1, Clouds.Count);
            }
            else { pos = 0; }
        }
        print(pos);

        if (screenCanvasSetter.Instance && !screenCanvasSetter.Instance.isLand)
        {
            if (pos == 0 || pos>3)
            {
                pos = Random.Range(1, 4);    
            }
        }
        TempPos = pos;
        if (Clouds[pos].position.x<800 && Clouds[pos].position.x > -800)
        {
            print("pos is invoke" + pos);
            Vector3 position = new Vector3(0, 0, 90);
            GameObject NewDrop = Instantiate(waterDrop, position, Quaternion.identity);
            drops.Add(NewDrop.GetComponent<Rigidbody2D>());
            NewDrop.GetComponent<WaterDrop>().spawnDrops = this; 
            NewDrop.transform.SetParent(Clouds[pos].transform);
            StartCoroutine(unParentChild(NewDrop));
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
            drops.Add(NewDrop.GetComponent<Rigidbody2D>());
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
        if (pos == TempPos || pos == posSpawn)
        {
            if (pos != 0 && pos % 4 == 0)
            {
                pos -= 2;

            }
            else if (pos == 0)
            {
                pos = 0 + Random.Range(1, Clouds.Count);
            }
            else { pos = 0; }
        }
        if (Clouds[pos].position.x < 800 && Clouds[pos].position.x > -800)
        {

            Vector3 position = new Vector3(Clouds[pos].position.x, 4, 0);
            GameObject newBottle = Instantiate(BottleDrop, position, Quaternion.identity);
            drops.Add(newBottle.GetComponent<Rigidbody2D>());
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
            if(TempPos == posSpawn)
            {
                posSpawn++;
            }
            if (Clouds[posSpawn].position.x < 800 && Clouds[posSpawn].position.x > -800)
            {
                print("pos is invoke" + posSpawn);

                Vector3 position = new Vector3(0, 0, 90);
                GameObject NewDrop = Instantiate(waterDrop, position, Quaternion.identity);
                NewDrop.GetComponent<WaterDrop>().spawnDrops = this;
                NewDrop.GetComponent<Rigidbody2D>().gravityScale = .08f;// Random.Range(.06f, .1f);
                NewDrop.transform.SetParent(Clouds[posSpawn].transform);
                drops.Add(NewDrop.GetComponent<Rigidbody2D>());
                StartCoroutine(unParentChild(NewDrop));
            }
            print("first call");
            yield return new WaitForSeconds(StaticValues.spawnSpeed);
            print("second call");

            posSpawn++;
            if (posSpawn>=5)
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
            if (pos == TempPos || pos == posSpawn)
            {
                if (pos != 0 && pos % 4 == 0)
                {
                    pos -= 2;

                }
                else if (pos == 0)
                {
                    pos = 0 + Random.Range(1, Clouds.Count);
                }
                else { pos = 0; }
            }
            if (Clouds[pos].position.x < 800 && Clouds[pos].position.x > -800)
            {
                Vector3 position = new Vector3(Clouds[pos].position.x, 4, 0);
                GameObject newBottle = Instantiate(BottleDrop, position, Quaternion.identity);
                drops.Add(newBottle.GetComponent<Rigidbody2D>());
            }
            yield return new WaitForSeconds(2f);
        }
    }
   
    private  void stopSpawn()
    {
        if (stopSpawning == true)
        {
            CancelInvoke("Spawn");
            CancelInvoke("BottleSpawn");
            StopAllCoroutines();
            Invoke("StopTimeScale", .5f);
        }
    }
    void StopTimeScale()
    {
        Time.timeScale = 0f;
    }

}
