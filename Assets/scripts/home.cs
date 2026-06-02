using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class home : MonoBehaviour
{
    public GameObject birdspanel,settingspanel;
    public Button yellowbtn, redbtn;
    int coin;
    public Text cointxt;
    // Start is called before the first frame update
    void Start()
    {
        coin = PlayerPrefs.GetInt("coin", 0);
        cointxt.text="coin : "+coin.ToString();
        if (coin >= 100)
        {
            yellowbtn.interactable = true;
        }
        if (coin >= 200)
        {
            yellowbtn.interactable = true;
            redbtn.interactable = true;
        }
        if (PlayerPrefs.HasKey("bought_yellow"))
        {
            yellowbtn.interactable = true;
            yellowbtn.GetComponentInChildren<Text>().text = "SELECT";
        }
        if (PlayerPrefs.HasKey("bought_red"))
        {
            redbtn.interactable = true;
            redbtn.GetComponentInChildren<Text>().text = "SELECT";
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onplaybtnclick()
    {
        SceneManager.LoadScene("flappybird");
    }
    public void onquitbtnclick()
    {
        Application.Quit();
    }

    public void onbirdsbtnclick()
    {
        birdspanel.SetActive(true);
    }
    public void onlevelbtnclick()
    {
        SceneManager.LoadScene("level");
    }
    public void ongreenbirdclick()
    {
        int i = 1;
        PlayerPrefs.SetInt("bird", i);
        birdspanel.SetActive(false);

    }

    public void onyellowbirdclick()
    {
        int i = 2;
        PlayerPrefs.SetInt("bird", i);
        if (PlayerPrefs.HasKey("bought_yellow"))
        {
            
        }
        else
        {
            coin -= 100;
            PlayerPrefs.SetInt("coin", coin);
            cointxt.text = "coin : " + coin.ToString();
        }
        yellowbtn.GetComponentInChildren<Text>().text = "SELECT";
        PlayerPrefs.SetInt("bought_yellow", i);
        birdspanel.SetActive(false);

    }

    public void onbluebirdclick()
    {
        int i = 3;
        PlayerPrefs.SetInt("bird", i);
        if (PlayerPrefs.HasKey("bought_red"))
        {

        }
        else
        {
            coin -= 200;
            PlayerPrefs.SetInt("coin", coin);
            cointxt.text = "coin : " + coin.ToString();
        }
        redbtn.GetComponentInChildren<Text>().text = "SELECT";
        PlayerPrefs.SetInt("bought_red", i);
        birdspanel.SetActive(false);

    }

    public void onsettingsbtnclick()
    {
        settingspanel.SetActive(true);
    }
    public void onsoundonoffbtnclick(int i)
    {
        PlayerPrefs.SetInt("sound", i);
        settingspanel.SetActive(false);
    }

    
}
