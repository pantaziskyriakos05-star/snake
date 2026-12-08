using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
public class player : MonoBehaviour
{
    public float speed = 5;
    float verspeed = 0;
    float horspeed = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        verspeed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        float hordir = Input.GetAxisRaw("Horizontal");
        float verdir = Input.GetAxisRaw("Vertical");
        if(hordir!=0 && horspeed == 0)
        {
            horspeed = speed * hordir;
            verspeed = 0;
            if (hordir == 1)
            {
                transform.localEulerAngles = new Vector3(0, 0, -90);
            }
            else
            {
                transform.localEulerAngles = new Vector3 (0, 0, 90);
            }
        }
        else if(verdir!=0 && verspeed == 0)
        {
            verspeed = speed * verdir;
            horspeed = 0;
            if(verdir == 1)
            {
                transform.localEulerAngles = new Vector3 (0, 0, 0);
            }
            else
            {
                transform.localEulerAngles = new Vector3 (0, 0, 180);
            }
        }
        transform.position += new Vector3(horspeed * Time.deltaTime, verspeed * Time.deltaTime, 0);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("1");
    }
}
