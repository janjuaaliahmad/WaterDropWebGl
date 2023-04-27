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

    void Start()
    {
        obj = GetComponent<Transform>();
        rig = GetComponent<Rigidbody2D>();
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Base"))
        {
            rig.bodyType = RigidbodyType2D.Static;
            full.SetActive(false);
            Destroy(full);
            Splash.SetActive(true);
            this.GetComponent<BoxCollider2D>().isTrigger = true;
            
            Invoke("DestroyWaterDrop", StaticValues.MaxLifeTimeAfterCollision);
        }
        if(collision.gameObject.CompareTag("PlasticBottle"))
        {
            DestroyWaterDrop();
        }
        if(collision.gameObject.CompareTag("RecycleDrop"))
        {
            DestroyWaterDrop();
        }
    }

    private void DestroyWaterDrop()
    {
        Destroy(this.gameObject);
    }
}
