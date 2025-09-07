using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class StoryController : MonoBehaviourPunCallbacks
{
    public GameObject[] pages;
    int index = 0;
    public void Swap()
    {
        photonView.RPC("Swap_RPC", RpcTarget.All);
    }
    [PunRPC]
    void Swap_RPC()
    {
        pages[index].SetActive(false);
        index++;
        if (index < pages.Length)
            pages[index].SetActive(true);
        else
        {
            MenuManager.Instance.OpenMenu("start");
        }
    }
}
