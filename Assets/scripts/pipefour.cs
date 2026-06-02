using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipefour : MonoBehaviour
{
    float speed = 0.001f;
    bool ismove = true;
    bool up;
    // Start is called before the first frame update
    void Start()
    {
       
        if (transform.position.y < 0.65)
        {
            up = true;
        }
        if (transform.position.y > 0.65)
        {
            up = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (up)
        {
            if (transform.position.y > 1.03f)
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
            if (transform.position.y < -0.05f)
            {
                ismove = true;
            }
        }

        if (!up)
        {
            if (transform.position.y < -0.05f)
            {
                ismove = false;
            }
            if (ismove)
            {
                transform.position = new Vector2(transform.position.x, transform.position.y - speed);
            }
            if (!ismove)
            {
                transform.position = new Vector2(transform.position.x, transform.position.y + speed);
            }
            if (transform.position.y > 1.03f)
            {
                ismove = true;
            }
        }
    }
}
