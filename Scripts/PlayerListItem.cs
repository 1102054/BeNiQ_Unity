using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Realtime;
using Photon.Pun;

public class PlayerListItem : MonoBehaviourPunCallbacks
{
    [SerializeField] Text text;
    Player player;
    void Start()
    {
        
    }
    public void SetUp(Player _player)
    {
        player = _player;
        text.text=_player.NickName;
    }
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if(otherPlayer == player)
        {
            Destroy(gameObject);
        }
    }
    public override void OnLeftRoom()
    {
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
