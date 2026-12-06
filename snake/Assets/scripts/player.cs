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
        horspeed = speed;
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
            transform.eulerAngles += new Vector3(0, 0, 90*hordir);
        }
        else if(verdir!=0 && verspeed == 0)
        {
            verspeed = speed * verdir;
            horspeed = 0;
            transform.eulerAngles += new Vector3(0, 0, 90*verdir);
        }
        transform.position += new Vector3(horspeed * Time.deltaTime, verspeed * Time.deltaTime, 0);
    }
}
