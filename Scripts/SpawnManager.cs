using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance;
    Spawnpoint[] spawnpoint;
    private void Awake()
    {
        Instance = this;
        spawnpoint=GetComponentsInChildren<Spawnpoint>();
    }
    public Transform GetSpawnpoint()
    {
        return spawnpoint[Random.Range(0, spawnpoint.Length)].transform;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
