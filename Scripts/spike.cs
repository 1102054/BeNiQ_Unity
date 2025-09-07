using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spike : MonoBehaviour
{
    public float amplitude = 30.0f; // 摆动的角度幅度
    public float speed = 2.0f; // 摆动的速度

    private float startTime;

    void Start()
    {
        startTime = Time.time;
    }

    void Update()
    {
        float angle = amplitude * Mathf.Sin(speed * (Time.time - startTime));
        transform.localRotation = Quaternion.Euler(0, 0, angle);
    }
}
