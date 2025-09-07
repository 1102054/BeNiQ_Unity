using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class marshmallow : MonoBehaviour
{
    public Transform green;
    public Transform pink;
    public Transform yellow;
    public Transform blue;

    private Vector3 greenPos;
    private Vector3 pinkPos;
    private Vector3 yellowPos;
    private Vector3 bluePos;

    void Start()
    {
        greenPos = green.position;
        pinkPos = pink.position; 
        yellowPos = yellow.position;
        bluePos = blue.position;

        StartCoroutine(MoveAndDisappear(green, greenPos - new Vector3(48, 0, 0), 3f));
        StartCoroutine(MoveAndDisappear(pink, pinkPos - new Vector3(48, 0, 0), 4f));
        StartCoroutine(MoveAndDisappear(yellow, yellowPos + new Vector3(48, 0, 0), 4f));
        StartCoroutine(MoveAndDisappear(blue, bluePos - new Vector3(48, 0, 0), 3f));
    }

    IEnumerator MoveAndDisappear(Transform obj, Vector3 targetPos, float duration)
    {
        Vector3 startPos = obj.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            obj.position = Vector3.Lerp(startPos, targetPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        obj.position = targetPos;

        yield return new WaitForSeconds(0.1f); // 等待0.1秒后消失

        obj.gameObject.SetActive(false); // 设置物体不活跃

        yield return new WaitForSeconds(1f); // 等待1秒后重新生成

        obj.position = startPos; // 将物体移动到原始位置
        obj.gameObject.SetActive(true); // 设置物体重新活跃

        StartCoroutine(MoveAndDisappear(obj, targetPos, duration)); // 重新开始协程
    }
}
