using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class birdfly : MonoBehaviour
{
    float speed = 5f;
    Rigidbody2D rb;
    int score = 0;
    public Text scoretxt;
    public Text cointxt;
    AudioSource audio;
    public AudioClip point, hit;
    Animator animator;
    bool isplay;
    int levelno;
    int sound;
    int coin;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audio = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        isplay = true;
        levelno = PlayerPrefs.GetInt("levelno", 1);
        sound = PlayerPrefs.GetInt("sound", 1);
        if (sound == 1)
        {
            audio.enabled = true;
        }
        if (sound == 2)
        {
            audio.enabled = false;
        }

        coin = PlayerPrefs.GetInt("coin", 0);
        cointxt.text ="coin : "+coin.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (isplay)
        {
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, speed);
            }
        }
        
    }

    

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "pipe" || collision.gameObject.tag == "bg")
        {
            isplay = false;
            audio.clip = hit;
            audio.Play();
            animator.SetTrigger("isdie");
            StartCoroutine(loadretry());
        }
    }

    IEnumerator loadretry()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("retry");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "pass")
        {
            score++;
            PlayerPrefs.SetInt("score", score);
            coin++;
            PlayerPrefs.SetInt("coin", coin);
            cointxt.text = "coin : " + coin.ToString();
            scoretxt.text=score.ToString();
            audio.clip = point;
            audio.Play();
            if(levelno == 1)
            {
                if (score == 10)
                {
                    SceneManager.LoadScene("win");
                }
            }
            if (levelno == 2)
            {
                if (score == 20)
                {
                    SceneManager.LoadScene("win");
                }
            }
            if (levelno == 3)
            {
                if (score == 30)
                {
                    SceneManager.LoadScene("win");
                }
            }
            if (levelno == 4)
            {
                if (score == 40)
                {
                    SceneManager.LoadScene("win");
                }
            }
        }
    }
}
