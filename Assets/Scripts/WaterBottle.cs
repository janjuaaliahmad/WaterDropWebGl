using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.UI;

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
    private AudioClip _RecyclePickClip;
    [SerializeField]
    private SpriteRenderer WaterSprite;
    [SerializeField]
    private Sprite fullBottle;
    [SerializeField]
    private GameObject CollectParticles;
    [SerializeField]
    private GameObject GameEndParticles;
    [SerializeField]
    private GameObject CapBottle;
    [SerializeField]
    private Transform particles_Parent;
    Queue<GameObject> CollectParticlesQueue = new Queue<GameObject>();
    public int speedx = 3;
    public TextMeshProUGUI TimerText;
    public float GameTime = 30;
    public TextMeshProUGUI score,HighScore;
    void Start()
    {
        
        transformComponent = GetComponent<Transform>();
        _audioSource= GetComponent<AudioSource>();
        _audioSource.clip = _bounceSoundClip;
     
        SpeedOfBottle.text = speedx.ToString();
        HighScore.text = PlayerPrefs.GetInt("ScoreIs",0).ToString();
    }
    
    public void UpdateLevelTimer(float totalSeconds)
    {
        int minutes = Mathf.FloorToInt(totalSeconds / 60f);
        int seconds = Mathf.RoundToInt(totalSeconds % 60f);
        if (seconds == 60)
        {
            seconds = 0;
            minutes += 1;
        }
        if(seconds == 0)
        {
            toStop = true;
            SpawnDrops.stopSpawning = true;
          //  instruction.text = "GameOver over press R to play again";
            PlayerPrefs.SetInt("ScoreIs", int.Parse(score.text.Trim()));
            GameEndParticles.SetActive(true);
            CapBottle.SetActive(true);
        }
        TimerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }
    public void RestartGame()
    {
        StaticValues.lives = 3;
        Time.timeScale = 1;
        SpawnDrops.stopSpawning = false;
        SceneManager.LoadScene(0);
    }

    void Update()
    {
      
        if (toStop == true) return;
        GameTime -= Time.deltaTime;
        UpdateLevelTimer(GameTime);
      /*  if (Input.GetKeyDown(KeyCode.R) )
        {
            StaticValues.lives = 3;
            Time.timeScale = 1;
            SpawnDrops.stopSpawning = false;
            SceneManager.LoadScene(0);
        }*/
        #region Buttons code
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
        #endregion
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
        }

        if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
        {
            if (Input.touchCount ==1 && !toStop)
            {
                Touch touch = Input.GetTouch(0);
                float touchDeltaPosition = touch.deltaPosition.x;
                transform.position += new Vector3(touchDeltaPosition * speedx * Time.deltaTime, 0, 0);
            }
        }
        else
        {
            if (!toStop)
            {
                float mouseX = Input.GetAxis("Mouse X");
                transform.position += new Vector3(mouseX * speedx * Time.deltaTime, 0, 0);
            }
        }
    
    }
    public void MoveLeft()
    {
      
        GetComponent<Rigidbody2D>().velocity = new Vector2(-speedx, 0);
    }
    public void MoveRight()
    {
        GetComponent<Rigidbody2D>().velocity = new Vector2(speedx, 0);
    }

    public void StopMove()
    {
        GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
    }
    private void FixedUpdate()
    {
        if (screenCanvasSetter.Instance && screenCanvasSetter.Instance.isLand)
        {
            if (transformComponent.position.x >= 14.5f)
            {
                toStop = true;
                stopbasket(13.5f, -0.4f);
                return;
            }
            if (transformComponent.position.x <= -14.5f)
            {
                toStop = true;
                stopbasket(-13.5f, 0.4f);
                return;
            }
        }
        else if(screenCanvasSetter.Instance && !screenCanvasSetter.Instance.isLand)
                {
            if (transformComponent.position.x >= 4.5f)
            {
                toStop = true;
                stopbasket(3.8f, -0.4f);
                return;
            }
            if (transformComponent.position.x <= -4.5f)
            {
                toStop = true;
                stopbasket(3.8f, 0.4f);
                return;
            }
        }
    }

    void stopbasket(float pos,float factor)
    {
        
        transformComponent.position=new Vector3(pos+factor, transformComponent.position.y, transformComponent.position.z);
        GetComponent<Rigidbody2D>().AddForce(Vector2.zero, ForceMode2D.Force);
        GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
        toStop = false;
    }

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
            if (sc==10)
            {
                speedx++;
                StaticValues.spawnSpeed -=.7f;
            }
            if (sc == 30)
            {
                speedx++;
                StaticValues.spawnSpeed -= .3f;
            }
            if (sc == 40)
            {
                speedx++;
                StaticValues.spawnSpeed -= .3f;
            }
            if (sc == 50)
            {
                speedx++;
                StaticValues.spawnSpeed -= .5f;
            }
            if (sc == 60)
            {
                speedx++;
                StaticValues.spawnSpeed -= .7f;
            }

            if(!CollectParticles.activeInHierarchy)
            {
                CollectParticles.SetActive(true);
                Invoke("disableParticles", .45f);
            }
        }
        if (collision.gameObject.CompareTag("PlasticBottle"))
        {
            int sc = int.Parse(score.text);
            sc -= 2;
            score.text = sc.ToString();
            LifeLogic();
            Destroy(collision.gameObject);
        } if (collision.gameObject.CompareTag("RecycleDrop"))
        {
            _audioSource.clip = _RecyclePickClip;
            _audioSource.Play();
            int sc = int.Parse(score.text);
            sc +=5;
            score.text = sc.ToString();
            /*// StaticValues.lives++; 
             life.text = StaticValues.lives.ToString();*/
            Destroy(collision.gameObject);
        }
    }
    void disableParticles()
    {
        CollectParticles.SetActive(false);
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
