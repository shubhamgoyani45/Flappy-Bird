using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class birdmanager : MonoBehaviour
{
    public GameObject green, yellow, red;
    int bird = 0;
    // Start is called before the first frame update
    void Start()
    {
        bird = PlayerPrefs.GetInt("bird", 1);
        if (bird == 1)
        {
            green.SetActive(true);
            yellow.SetActive(false);
            red.SetActive(false);
        }
        if (bird == 2)
        {
            yellow.SetActive(true);
            green.SetActive(false);
            red.SetActive(false);
        }
        if (bird == 3)
        {
            red.SetActive(true);
            yellow.SetActive(false);
            green.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
