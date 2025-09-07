using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using System.IO;

public class PlayerManager : MonoBehaviour
{
    PhotonView PV;
    public GameObject controller;
    private void Awake()
    {
        PV = GetComponent<PhotonView>();
        // controller = GameObject.Find("gummybear");
    }
    // Start is called before the first frame update
    void Start()
    {
        if (PV.IsMine && PhotonNetwork.IsMasterClient)
        {
            CreateController();
        }
    }
    void CreateController()
    {
        print(controller);
        if (controller == null)
        {
            Transform spawnpoint = SpawnManager.Instance.GetSpawnpoint();
            print(spawnpoint); 
            controller = PhotonNetwork.Instantiate(Path.Combine("PhotonPrefab", "PlayerController"), spawnpoint.position, spawnpoint.rotation, 0);
            Camera.main.GetComponent<ThirdPersonCamera>().target = controller.transform;
        }
        // controller.transform.position = spawnpoint.transform.position;
        // controller.transform.rotation = spawnpoint.transform.rotation;
        print("Controller");
    }
    public void Die()
    {
        PhotonNetwork.Destroy(controller);
        CreateController();
    }

}
