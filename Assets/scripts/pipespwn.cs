using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipespwn : MonoBehaviour
{
    public GameObject pipe2,pipelevel1,pipelevel12,pipelevel3,pipelevel32,pipe4;
    float x = 0;
    int levelno;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("spwnpipe", 0.3f, 0.3f);
        levelno = PlayerPrefs.GetInt("levelno", 1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void spwnpipe()
    {
        if(levelno == 1)
        {
            
            int c = Random.Range(1, 3);
            if (c == 1)
            {
                x += 6f;
                float y = Random.Range(-6.15f,-3.89f);
                Vector2 offset = new Vector2(x, y);
                Instantiate(pipelevel1, offset, Quaternion.identity);
            }
            if (c == 2)
            {
                x += 6f;
                float y = Random.Range(3.8f,7.9f);
                Vector2 offset = new Vector2(x, y);
                Instantiate(pipelevel12, offset, Quaternion.identity);
            }
        }
        if (levelno == 2)
        {
            x += 6f;
            float y = Random.Range(-0.09f, 1.04f);
            Vector2 offset = new Vector2(x, y);
            Instantiate(pipe2, offset, Quaternion.identity);
        }
        if (levelno == 3)
        {
            int c = Random.Range(1, 3);
            if (c == 1)
            {
                x += 6f;
                float y = Random.Range(-6.15f, -3.89f);
                Vector2 offset = new Vector2(x, y);
                Instantiate(pipelevel3, offset, Quaternion.identity);
            }
            if (c == 2)
            {
                x += 6f;
                float y = Random.Range(3.8f, 7.9f);
                Vector2 offset = new Vector2(x, y);
                Instantiate(pipelevel32, offset, Quaternion.identity);
            }
        }
        if (levelno == 4)
        {
            x += 6f;
            float y = Random.Range(-0.09f, 1.04f);
            Vector2 offset = new Vector2(x, y);
            Instantiate(pipe4, offset, Quaternion.identity);
        }
        
    }
}
