using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviourPunCallbacks
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private bool isGrounded = true;

    private bool playerASpacePressed = false;
    private bool playerBSpacePressed = false;
    private Vector3 moveDirection = Vector3.zero;
    public Transform resetPos;
    public PhotonView PV;



    // public Transform resetPos;
    // PlayerMovement playerMovement;

    // Start is called before the first frame update
    // void Start()
    // {
    //     //ResetPos();
    //     playerMovement = GetComponent<PlayerMovement>();
    // }
    void Update()
    {
        if (PhotonNetwork.IsConnected && PhotonNetwork.InRoom)
        {
            HandleInput();
        }
        // if (Input.GetAxis("Horizontal") != 0f && !PhotonNetwork.IsMasterClient)
        // {
        //     playerMovement.moveHorizontal = true;
        // }
        // else
        // {
        //     playerMovement.moveHorizontal = false;
        // }
        // if (Input.GetAxis("Vertical") != 0f && PhotonNetwork.IsMasterClient)
        // {
        //     playerMovement.moveVertical = true;
        // }
        // else
        // {
        //     playerMovement.moveVertical = false;
        // }
    }
 void HandleInput()
    {
        Vector3 move = Vector3.zero;
        bool jump = false;

        // 玩家A (ActorNumber 1) 使用 W 和 S 控制前後
        if (PhotonNetwork.LocalPlayer.ActorNumber == 1)
        {
            if (Input.GetKey(KeyCode.W))
            {
                move.z += 1;
            }
            if (Input.GetKey(KeyCode.S))
            {
                move.z -= 1;
            }
            if (Input.GetKey(KeyCode.Space))
            {
                jump = true;
            }
        }

        // 玩家B (ActorNumber 2) 使用 A 和 D 控制左右
        if (PhotonNetwork.LocalPlayer.ActorNumber == 2)
        {
            if (Input.GetKey(KeyCode.A))
            {
                move.x -= 1;
            }
            if (Input.GetKey(KeyCode.D))
            {
                move.x += 1;
            }
            if (Input.GetKey(KeyCode.Space))
            {
                jump = true;
            }
        }

        if (move != Vector3.zero)
        {
            PV.RPC("SyncMove", RpcTarget.MasterClient, move);
        }

        if (jump)
        {
            PV.RPC("SyncJump", RpcTarget.MasterClient);
        }
    }

    [PunRPC]
    void SyncMove(Vector3 move, PhotonMessageInfo info)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            moveDirection = move;
            PV.RPC("Move", RpcTarget.All, moveDirection);
        }
    }

    [PunRPC]
    void SyncJump(PhotonMessageInfo info)
    {
        if (PhotonNetwork.IsMasterClient && isGrounded)
        {
            if (info.Sender.ActorNumber == 1)
            {
                playerASpacePressed = true;
            }

            if (info.Sender.ActorNumber == 2)
            {
                playerBSpacePressed = true;
            }

            // 只有在两位玩家都按下空格键时才跳跃
            if (playerASpacePressed && playerBSpacePressed)
            {
                PV.RPC("Jump", RpcTarget.All);
                playerASpacePressed = false;
                playerBSpacePressed = false;
            }
        }
    }

    [PunRPC]
    void Move(Vector3 move)
    {
        transform.Translate(move * moveSpeed * Time.deltaTime);
    }

    [PunRPC]
    void Jump()
    {
        if (isGrounded)
        {
            GetComponent<Rigidbody>().AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    public void ResetPos()
    {
        if (resetPos != null) // 检查重生点是否存在
        {
            transform.position = resetPos.position;
            transform.rotation = resetPos.rotation;
        }
    }
}
