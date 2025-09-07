using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Photon.Realtime;

public class Launcher : MonoBehaviourPunCallbacks
{
    public static Launcher Instance;
    public InputField roomNameInputField;
    public Text roomNameText;

    public Transform playerListContent;
    public GameObject playerListItemPrefab;

    public Transform roomListContent;
    public GameObject roomListItemPrefab;
    public GameObject startGameButton;
    public bool Connect = false;
    public GameObject storyBtn;

    public Text errorText;
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        ToMain();
    }
    public void CreateRoom()
    {
        if (string.IsNullOrEmpty(roomNameInputField.text))
            return;

        PhotonNetwork.CreateRoom(roomNameInputField.text);
        MenuManager.Instance.OpenMenu("loading");
    }
    public void ToMain()
    {
        MenuManager.Instance.OpenMenu("main");
    }
    public void ToLobby()
    {
        if (!Connect)
        {
            PhotonNetwork.ConnectUsingSettings();
            Debug.Log("Connecting to Master");
            MenuManager.Instance.OpenMenu("loading");
            Connect = true;
        }
        else
        {
            MenuManager.Instance.OpenMenu("title");
        }
    }
    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to Master");
        PhotonNetwork.JoinLobby();
        PhotonNetwork.AutomaticallySyncScene = true;
    }
    public override void OnJoinedLobby()
    {
        Debug.Log("Joined Lobby");
        MenuManager.Instance.OpenMenu("title");
        PhotonNetwork.NickName = "Player " + Random.Range(0, 1000).ToString("0000");
    }
    public override void OnJoinedRoom()
    {
        MenuManager.Instance.OpenMenu("room");
        roomNameText.text = PhotonNetwork.CurrentRoom.Name;

        Player[] players = PhotonNetwork.PlayerList;
        foreach (Transform child in playerListContent)
        {
            Destroy(child.gameObject);
        }
        for (int i = 0; i < players.Length; i++)
        {
            Instantiate(playerListItemPrefab, playerListContent)
                .GetComponent<PlayerListItem>().SetUp(players[i]);
        }
        startGameButton.SetActive(PhotonNetwork.IsMasterClient);
    }
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (Transform trans in roomListContent)
        {
            Destroy(trans.gameObject);
        }
        for (int i = 0; i < roomList.Count; i++)
        {
            if (!roomList[i].RemovedFromList)
                Instantiate(roomListItemPrefab, roomListContent).GetComponent<RoomListItem>().SetUp(roomList[i]);
        }
    }
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Instantiate(playerListItemPrefab, playerListContent).GetComponent<PlayerListItem>().SetUp(newPlayer);
    }
    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        startGameButton.SetActive(PhotonNetwork.IsMasterClient);
    }
    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
        MenuManager.Instance.OpenMenu("loading");
    }
    public void Quit()
    {
        Application.Quit(1);
    }
    public void StartStory()
    {
        photonView.RPC("StartStory_RPC", RpcTarget.All);
    }
    public void StartGame()
    {
        photonView.RPC("Load_RPC", RpcTarget.All);
        PhotonNetwork.LoadLevel(1);
    }
    public override void OnLeftRoom()
    {
        MenuManager.Instance.OpenMenu("title");
    }
    public void JoinRoom(RoomInfo info)
    {
        PhotonNetwork.JoinRoom(info.Name);
        MenuManager.Instance.OpenMenu("loading");
    }
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        errorText.text = "Room Creation Failed :" + message;
        MenuManager.Instance.OpenMenu("error");
    }

    [PunRPC]
    void StartStory_RPC()
    {
        print("t");
        if (!PhotonNetwork.IsMasterClient)
            storyBtn.SetActive(false);
        MenuManager.Instance.OpenMenu("story");
    }
    [PunRPC]
    void Load_RPC()
    {
        MenuManager.Instance.OpenMenu("loading");
    }
}
