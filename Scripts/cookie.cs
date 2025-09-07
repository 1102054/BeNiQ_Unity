using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cookie : MonoBehaviour
{
    // public GameObject CookiePrefab;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 在一段时间后执行销毁旧饼干和激活新饼干的操作
            StartCoroutine(Hide());
        }
    }

    // void Update()
    // {
    //     if(gameObject.SetActive == false)
    //     {
    //         StartCoroutine(Open());
    //     }
    // }

    IEnumerator Hide()
    {
        // 等待1秒
        yield return new WaitForSeconds(2f);

        // 隱藏旧饼干
        gameObject.SetActive(false);

        yield return new WaitForSeconds(3f);

        // 激活新饼干
        gameObject.SetActive(true);
    }

    IEnumerator Open()
    {
        yield return new WaitForSeconds(3f);

        // 激活新饼干
        gameObject.SetActive(true);
    }
}
