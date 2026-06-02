using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipemovelevelthree : MonoBehaviour
{
    float speed = 0.001f;
    bool ismove = true;
    bool up;
    // Start is called before the first frame update
    void Start()
    {
        if (transform.position.y > -5f)
        {
            up = true;
        }
        if (transform.position.y < -5f)
        {
            up = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (up)
        {
            if (transform.position.y < -6.15f)
            {
                ismove = true;
            }
            if (ismove)
            {
                transform.position = new Vector2(transform.position.x, transform.position.y + speed);
            }
            if (!ismove)
            {
                transform.position = new Vector2(transform.position.x, transform.position.y - speed);
            }
            if (transform.position.y > -3.88f)
            {
                ismove = false;
            }
        }

        if (!up)
        {
            if (transform.position.y > -3.88f)
            {
                ismove = true;
            }
            if (ismove)
            {
                transform.position = new Vector2(transform.position.x, transform.position.y - speed);
            }
            if (!ismove)
            {
                transform.position = new Vector2(transform.position.x, transform.position.y + speed);
            }
            if (transform.position.y < -6.15f)
            {
                ismove = false;
            }
        }
    }
}
