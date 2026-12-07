using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Photon.Realtime;
using System.Text;
public class GameSceneManager : MonoBehaviourPunCallbacks
{
    [SerializeField]
    List<string> messageList = new List<string>();

    [SerializeField]
    TextMeshProUGUI messageText;
    
    private PhotonView _pv;

    public Dictionary<Player, bool> alivePlayerMap = new Dictionary<Player, bool>();

    void Start()
    {
        _pv = this.gameObject.GetComponent<PhotonView>();

        if (PhotonNetwork.CurrentRoom == null)
        {
            SceneManager.LoadScene("LobbyScene");
            return;
        }
        else
        {
            InitGame();
        }
    }

    public void InitGame()
    {
        alivePlayerMap.Clear();
        foreach (var player in PhotonNetwork.CurrentRoom.Players.Values)
        {
            alivePlayerMap[player] = true;
        }

        float spawnPointX = Random.Range(-1.0f, 5.5f);
        float spawnPointZ = Random.Range(5.0f, 11.0f);
        float randomY = 2;
        Quaternion rotation = Quaternion.Euler(0, randomY, 0);

        PhotonNetwork.Instantiate("PhotonPlayer", new Vector3(spawnPointX, 0, spawnPointZ), rotation);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        alivePlayerMap[newPlayer] = true;
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if (alivePlayerMap.ContainsKey(otherPlayer))
        {
            alivePlayerMap.Remove(otherPlayer);
        }

        if (PhotonNetwork.IsMasterClient)
        {
            CheckGameOver();
            SceneManager.LoadScene("GameScene");
        }
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("LobbyScene");
    }

    public void CallRpcPlayerDead()
    {
        _pv.RPC("RpcLocalPlayerDead", RpcTarget.All);
    }

    [PunRPC]
    void RpcLocalPlayerDead(PhotonMessageInfo info)
    {
        if (alivePlayerMap.ContainsKey(info.Sender))
        {
            alivePlayerMap[info.Sender] = false;
        }
        if (PhotonNetwork.IsMasterClient)
        {
            CheckGameOver();
            
        }
    }

    bool CheckGameOver()
    {
        int aliveCount = 0;
        foreach(bool isAlive in alivePlayerMap.Values)
        {
            if (isAlive) aliveCount++;
        }

        if (aliveCount <=1)
        {
            Debug.Log("Game Over! Loading next level for everyone.");
            PhotonNetwork.LoadLevel("GameScene");
            InitGame();
        }
        return false;
    }

    public void CallRpcSendMessageToAll(string message)
    {
        _pv.RPC("RpcSendMessage", RpcTarget.All, message);
    }

    [PunRPC]
    void RpcSendMessage(string message, PhotonMessageInfo info)
    {
        if (messageList.Count >= 3)
        {
            messageList.RemoveAt(0);
        }

        messageList.Add($"[{info.Sender.NickName}]: {message}");
        UpdateMessage();
    }

    void UpdateMessage()
    {
        if (messageText != null)
        {
            messageText.text = string.Join("\n", messageList);
        }
    }
}
