using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class levels : MonoBehaviour
{
    int levelno,maxlevel;
    public Button[] levelbtn;
    public Sprite tick;
    // Start is called before the first frame update
    void Start()
    {
        levelno = PlayerPrefs.GetInt("levelno", 1);
        maxlevel = PlayerPrefs.GetInt("maxlevel", 1);
        for (int i = 0; i < maxlevel; i++)
        {
            if (i+1 == maxlevel)
            {
                levelbtn[i].interactable = true;
            }
           
            if (PlayerPrefs.HasKey("clevel_" + (i+1)))
            {
                levelbtn[i].GetComponent<Image>().sprite = tick;
                levelbtn[i].interactable = true;
            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onlevelnumbtnclick(int i)
    {
        PlayerPrefs.SetInt("levelno", i);
        SceneManager.LoadScene("flappybird");
    }
}
