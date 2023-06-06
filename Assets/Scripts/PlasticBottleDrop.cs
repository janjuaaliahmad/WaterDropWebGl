using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class PlasticBottleDrop : MonoBehaviour
{
    // Start is called before the first frame update
    private Transform obj;
    public Rigidbody2D rig;

    void Start()
    {
        obj = GetComponent<Transform>();
        rig = GetComponent<Rigidbody2D>();
        
        
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Base"))
        {
            Invoke("DestroyBottle",1f);
        }
    }

    private void DestroyBottle()
    {
        Destroy(this.gameObject);
    }
}
