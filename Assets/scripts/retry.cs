using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class retry : MonoBehaviour
{
    int score = 0;
    public Text scoretxt;
    // Start is called before the first frame update
    void Start()
    {
        score = PlayerPrefs.GetInt("score", 0);
        scoretxt.text = score.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void onretrybtnclick()
    {
        SceneManager.LoadScene("flappybird");
    }
    public void onquitbtnclick()
    {
        Application.Quit();
    }
}
