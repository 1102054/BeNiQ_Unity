using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gravitychange : MonoBehaviour
{
    public float gravityScale = 1.0f; // 自定义重力缩放比例

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector3 customGravity = Physics.gravity * gravityScale;
        rb.AddForce(customGravity - Physics.gravity, ForceMode.Acceleration); // 施加自定义重力
    }
}
