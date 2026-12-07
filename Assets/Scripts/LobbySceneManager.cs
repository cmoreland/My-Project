using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Photon.Realtime;
using System.Text;
public class LobbySceneManager : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private TMP_InputField inputRoomName;

    [SerializeField]
    public TextMeshProUGUI roomListText;

    [SerializeField]
    private TMP_InputField inputPlayerName;

    void Start()
    {
        if (!PhotonNetwork.IsConnected)
        {
            SceneManager.LoadScene("StartScene");
        }
        else
        {
            if (PhotonNetwork.CurrentLobby == null)
            {
                PhotonNetwork.JoinLobby();
            }
        }
    }

    public override void OnConnectedToMaster()
    {
        print("Connected to Master");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        print("Joined Lobby");
    }

    public string GetRoomName()
    {
        string roomName = inputRoomName.text;
        return roomName.Trim();
    }

    public string GetPlayerName()
    {
        string playerName = inputPlayerName.text;
        return playerName.Trim();
    }

    public void OnClickJoinRoom()
    {
        string playerName = GetPlayerName();
        if (string.IsNullOrEmpty(playerName))
        {
            Debug.LogError("Player name is empty! Please enter a valid name.");
            return;
        }

        PhotonNetwork.LocalPlayer.NickName = playerName;

        string roomName = GetRoomName();
        if (!string.IsNullOrEmpty(roomName))
        {
            PhotonNetwork.JoinRoom(roomName);
        }
        else
        {
            Debug.LogError("Invalid Room Name! Please try again.");
        }
    }

    public void OnClickCreateRoom()
    {
        string playerName = GetPlayerName();
        if (string.IsNullOrEmpty(playerName))
        {
            Debug.LogError("Player name is empty! Please enter a valid name.");
            return;
        }

        PhotonNetwork.LocalPlayer.NickName = playerName;

        string roomName = GetRoomName();
        if (!string.IsNullOrEmpty(roomName))
        {
            PhotonNetwork.CreateRoom(roomName);
        }
        else
        {
            Debug.LogError("Invalid Room Name! Please try again.");
        }
    }

    public override void OnJoinedRoom()
    {
        print("Joined Room: " + PhotonNetwork.CurrentRoom.Name);
        SceneManager.LoadScene("RoomScene");
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        StringBuilder sb = new StringBuilder();
        foreach (RoomInfo room in roomList)
        {
            if (room.PlayerCount > 0)
            {
                sb.AppendLine($"Room Name: {room.Name}  Player Count: {room.PlayerCount}");
            }

            roomListText.text = sb.ToString();
        }
    }
}
