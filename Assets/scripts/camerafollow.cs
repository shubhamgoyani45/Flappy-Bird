using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camerafollow : MonoBehaviour
{
    public Transform targetbird1, targetbird2, targetbird3;
    Vector2 offset;
    int bird = 0;
    // Start is called before the first frame update
    void Start()
    {
        bird = PlayerPrefs.GetInt("bird", 1);
        if (bird == 1)
        {
            offset = transform.position - targetbird1.position;
        }
        if (bird == 2)
        {
            offset = transform.position - targetbird2.position;
        }
        if (bird == 3)
        {
            offset = transform.position - targetbird3.position;
        }


    }

    // Update is called once per frame
    void Update()
    {
        if (bird == 1)
        {
            transform.position = new Vector3(targetbird1.position.x + offset.x, transform.position.y, transform.position.z);
        }
        if (bird == 2)
        {
            transform.position = new Vector3(targetbird2.position.x + offset.x, transform.position.y, transform.position.z);
        }
        if (bird == 3)
        {
            transform.position = new Vector3(targetbird3.position.x + offset.x, transform.position.y, transform.position.z);
        }

    }
}
