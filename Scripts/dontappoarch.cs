using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dontappoarch : MonoBehaviour
{
    public GameObject npc;
    // Start is called before the first frame update
    void Start()
    {
        npc.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other) {
        npc.SetActive(true);
    }
}
