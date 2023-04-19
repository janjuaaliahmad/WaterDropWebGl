using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class WaterBottle : MonoBehaviour
{
    // Start is called before the first frame update
    public  Transform transformComponent;
    public TextMeshProUGUI SpeedOfBottle;
    public TextMeshProUGUI life, instruction;
    public bool toStop=false;
    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip _bounceSoundClip;
    [SerializeField]
    private AudioClip _pointGainClip;
    [SerializeField]
    private AudioClip _LifeLossClip;
    [SerializeField]
    private SpriteRenderer WaterSprite;
    [SerializeField]
    private Sprite fullBottle;

    public int speedx = 3;

    public TextMeshProUGUI score,HighScore;
    void Start()
    {
        
        transformComponent = GetComponent<Transform>();
        _audioSource= GetComponent<AudioSource>();
        _audioSource.clip = _bounceSoundClip;
        SpeedOfBottle.text = speedx.ToString();
        HighScore.text = PlayerPrefs.GetInt("ScoreIs",0).ToString();
    }
    bool startMove = false,isLeftMove;
    // Update is called once per frame
    void Update()
    {
        
        if (toStop == true) return;

        if (Input.GetKeyDown(KeyCode.UpArrow)) increseSpeed();
        if (Input.GetKeyDown(KeyCode.DownArrow)) decreaseSpeed();

        if (Input.GetKeyDown(KeyCode.R) )
        {
            StaticValues.lives = 3;
            Time.timeScale = 1;
            SpawnDrops.stopSpawning = false;
            SceneManager.LoadScene(0);
        }
       /* if(startMove)
        {
            if(isLeftMove)
            {
                GetComponent<Rigidbody2D>().velocity = new Vector2(-speedx, 0);
            }
            else
            {
                GetComponent<Rigidbody2D>().velocity = new Vector2(speedx, 0);
            }
        }*/
        /* if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
         {
             GetComponent<Rigidbody2D>().velocity = new Vector2(speedx, 0);
         }
         else if(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
         {
             GetComponent<Rigidbody2D>().velocity = new Vector2(-speedx, 0);
         } 
         if (Input.GetKeyUp(KeyCode.D) || Input.GetKeyUp(KeyCode.RightArrow))
         {
             GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
         }
         else if(Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.LeftArrow))
         {
             GetComponent<Rigidbody2D>().velocity = new Vector2(-0, 0);
         }*/
    }
    public void MoveLeft()
    {
       isLeftMove = true;
        startMove = true;
        GetComponent<Rigidbody2D>().velocity = new Vector2(-speedx, 0);
    }
    public void MoveRight()
    {
        isLeftMove = false;
        startMove = true;
        GetComponent<Rigidbody2D>().velocity = new Vector2(speedx, 0);
    }

    public void StopMove()
    {
        startMove = false;
        GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
    }
    private void FixedUpdate()
    {
        if (transformComponent.position.x >= 14.5f)
        {
            _audioSource.clip = _bounceSoundClip;
            _audioSource.Play();
            toStop = true;
            stopbasket(16.5f,-0.4f);

            return;
        }
        if (transformComponent.position.x <= -14.5f)
        {
            _audioSource.clip = _bounceSoundClip;
            _audioSource.Play();
            toStop = true;
            stopbasket(-16.5f, 0.4f);
            return;
        }
    }

    void stopbasket(float pos,float factor)
    {
        
        transformComponent.position=new Vector3(pos+factor, transformComponent.position.y, transformComponent.position.z);
        GetComponent<Rigidbody2D>().AddForce(Vector2.zero, ForceMode2D.Force);
        GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
        toStop = false;
    }

    void increseSpeed()
    {
        if (speedx < 10)
        {
            speedx++;
            SpeedOfBottle.text = speedx.ToString();
        }
    }

    void decreaseSpeed()
    {
        if (speedx > 1)
        {
            speedx--;
            SpeedOfBottle.text = speedx.ToString();
        }

    }
    BoxCollider2D collider2D;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Drop"))
        {
            _audioSource.clip = _pointGainClip;
            _audioSource.Play();
            Destroy(collision.gameObject);
            int sc = int.Parse(score.text);
            sc++;
            score.text = sc.ToString();   
            if (sc>10)
            {
                speedx++;
                WaterSprite.sprite = fullBottle;
                Vector3 tempPos = WaterSprite.transform.localPosition;
                tempPos.y = 0.75f;
                WaterSprite.transform.localPosition =tempPos;
                collider2D = GetComponent<BoxCollider2D>();
              //  collider2D.offset = new Vector2(collider2D.offset.x, 2.343157f);
             //   collider2D.size = new Vector2(collider2D.size.x, 6.612345f);
            }
            if (sc >= 30)
            {
                speedx++;
            }
            if (sc >= 40)
            {
                speedx++;
            }
            if (sc >= 50)
            {
                speedx++;
            }
            if (sc >= 60)
            {
                speedx++;
            }

        }
        if (collision.gameObject.CompareTag("PlasticBottle"))
        {
            LifeLogic();
            Destroy(collision.gameObject);
        }
    }
    public void LifeLogic()
    {
        _audioSource.clip = _LifeLossClip;
        _audioSource.Play();
        if (StaticValues.lives > 0)
        {
            
            StaticValues.lives--;
            life.text = StaticValues.lives.ToString();
        }
        else
        {
            SpawnDrops.stopSpawning = true;
            instruction.text = "GameOver over press R to play again";
            PlayerPrefs.SetInt("ScoreIs", int.Parse(score.text.Trim()));
            Time.timeScale = 0;
        }
    }
}
