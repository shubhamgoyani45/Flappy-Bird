using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class win : MonoBehaviour
{
    int levels,maxlevel;
    // Start is called before the first frame update
    void Start()
    {
        levels = PlayerPrefs.GetInt("levelno", 1);
        maxlevel = PlayerPrefs.GetInt("maxlevel", 1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onnextbtnclick()
    {
        PlayerPrefs.SetInt("clevel_"+levels, levels);
        levels++;
        PlayerPrefs.SetInt("levelno", levels);
        if (levels > maxlevel)
        {
            maxlevel = levels;
            PlayerPrefs.SetInt("maxlevel", maxlevel);
        }
        SceneManager.LoadScene("flappybird");
    }
    public void onquitbtnclick()
    {
        Application.Quit();
    }
}
