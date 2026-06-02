using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipemovelevelthreetwo : MonoBehaviour
{
    float speed = 0.001f;
    bool ismove = true;
    bool up;
    // Start is called before the first frame update
    void Start()
    {
        if (transform.position.y > 5.8f)
        {
            up = false;
        }
        if (transform.position.y < 5.8f)
        {
            up = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (up)
        {
            if (transform.position.y < 3.8f)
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
            if (transform.position.y > 7.8f)
            {
                ismove = false;
            }
        }

        if (!up)
        {
            if (transform.position.y > 6.8f)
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
            if (transform.position.y < 3.8f)
            {
                ismove = false;
            }
        }
    }
}
