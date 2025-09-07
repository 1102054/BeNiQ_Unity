using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lollipop : MonoBehaviour
{
    public Transform objectA;
    public Transform objectB;
    public float rotationSpeed = 72f; // 每秒旋转360度，因此旋转速度为36度/秒

    void Update()
    {
        // 计算当前的旋转角度
        float currentAngle = Time.time * rotationSpeed;

        // 创建绕 Y 轴旋转的旋转
        Quaternion rotation = Quaternion.AngleAxis(currentAngle, Vector3.up);

        // 应用旋转到 ObjectA
        objectA.rotation = rotation * objectB.rotation;
    }

}
