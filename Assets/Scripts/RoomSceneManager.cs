using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Photon.Realtime;
using System.Text;
public class RoomSceneManager : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private TextMeshProUGUI textRoomName;

    [SerializeField]
    public TextMeshProUGUI textPlayerList;

    [SerializeField]
    private Button buttonStartGame;

    [SerializeField]
    private Image panelToChangeColor;

    void Start()
    {
        if (PhotonNetwork.CurrentRoom == null)
        {
            SceneManager.LoadScene("LobbyScene");
            return;
        }

        textRoomName.text = "Room: " + PhotonNetwork.CurrentRoom.Name;
        UpdatePlayerList();
    }

    private void UpdatePlayerList()
    {
        StringBuilder sb = new StringBuilder();

        foreach (var player in PhotonNetwork.CurrentRoom.Players.Values)
        {
            sb.AppendLine("- " + player.NickName);
        }
        textPlayerList.text = sb.ToString();

        if (buttonStartGame != null)
        {
            buttonStartGame.interactable = PhotonNetwork.IsMasterClient;
        }
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerList();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerList();
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        UpdatePlayerList();
    }

    public void OnClickStartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OnClickLeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("StartScene");
    }
}
