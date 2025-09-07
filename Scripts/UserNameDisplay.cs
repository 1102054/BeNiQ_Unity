using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class UserNameDisplay : MonoBehaviour
{
    [SerializeField] PhotonView playerPV;
    [SerializeField] Text text;
    // Start is called before the first frame update
    void Start()
    {
        text.text = playerPV.Owner.NickName;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
