using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class WaterDrop : MonoBehaviour
{
    // Start is called before the first frame update
    private Transform obj;
    public GameObject full, Splash;
    public Rigidbody2D rig;
    bool isHit = false;
    public SpawnDrops spawnDrops;
    void Start()
    {
        obj = GetComponent<Transform>();
        rig = GetComponent<Rigidbody2D>();
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Base"))
        {
            DestroyWaterDrop();
        }
        if(collision.gameObject.CompareTag("PlasticBottle"))
        {
            DestroyWaterDrop();
        }
        if(collision.gameObject.CompareTag("RecycleDrop"))
        {
            DestroyWaterDrop();
        }
        if(collision.gameObject.CompareTag("Drop"))
        {
            if(!collision.gameObject.GetComponent<WaterDrop>().isHit)
            {
               /* collision.gameObject.GetComponent<WaterDrop>().isHit = true;
                collision.gameObject.GetComponent<Rigidbody2D>().gravityScale = .35f;
                isHit = true;
                rig.gravityScale = Random.Range(.06f, .1f);*/
            }
               
           
        }
    }

    private void DestroyWaterDrop()
    {
        if (spawnDrops != null)
        {
            //spawnDrops.Spawn();
        }
        Destroy(this.gameObject);
    }
}
