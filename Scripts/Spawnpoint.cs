using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawnpoint : MonoBehaviour
{
    [SerializeField] GameObject graphics;
    void Start()
    {
        graphics.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
