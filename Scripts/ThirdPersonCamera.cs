using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5.0f;
    public float height = 2.0f;
    public float rotationDamping = 3.0f;
    public float heightDamping = 2.0f;
    public float rotationSpeed = 5.0f; // 攝像機旋轉速度

    private float currentRotationAngle;
    private float currentHeight;

    void Start()
    {
        if (target)
        {
            currentRotationAngle = target.eulerAngles.y;
            currentHeight = target.position.y + height;
        }
    }

    void LateUpdate()
    {
        if (!target) return;

        // 攝像機旋轉控制
        if (Input.GetMouseButton(0)) // 左鍵控制攝像機旋轉，1是右
        {
            currentRotationAngle += Input.GetAxis("Mouse X") * rotationSpeed;
        }

        // 計算所需的高度
        float wantedHeight = target.position.y + height;

        // 平滑高度
        currentHeight = Mathf.Lerp(currentHeight, wantedHeight, heightDamping * Time.deltaTime);

        // 轉換旋轉角度為旋轉
        Quaternion currentRotation = Quaternion.Euler(0, currentRotationAngle, 0);

        // 設置攝像機位置
        transform.position = target.position;
        transform.position -= currentRotation * Vector3.forward * distance;
        transform.position = new Vector3(transform.position.x, currentHeight, transform.position.z);

        // 始終朝向目標
        transform.LookAt(target);
    }
}
