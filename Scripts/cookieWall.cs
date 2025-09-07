using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cookieWall : MonoBehaviour
{
    public Transform objectA;
    public Transform objectB;
    private Vector3 originalPosA;
    private Vector3 originalPosB;
    void Start()
    {
        originalPosA = objectA.position;
        originalPosB = objectB.position;

        StartCoroutine(MoveObject(objectA, originalPosA + new Vector3(10, 0, 0), 3f));
        StartCoroutine(MoveObject(objectB, originalPosB - new Vector3(10, 0, 0), 3f));
    }

    IEnumerator MoveObject(Transform obj, Vector3 targetPos, float duration)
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

        yield return new WaitForSeconds(3f);

        StartCoroutine(MoveObject(obj, startPos, duration));
    }
}
