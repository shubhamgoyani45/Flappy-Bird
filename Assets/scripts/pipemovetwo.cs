using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipemovetwo : MonoBehaviour
{
    float speed = 0.001f;
    bool ismove = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y > 7.9f)
        {
            ismove = false;
        }
        if (ismove)
        {
            transform.position = new Vector2(transform.position.x, transform.position.y + speed);
        }
        if (!ismove)
        {
            transform.position = new Vector2(transform.position.x, transform.position.y - speed);
        }
        if (transform.position.y < 2.3f)
        {
            ismove = true;
        }
    }
}
