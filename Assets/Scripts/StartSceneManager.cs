using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;


public class StartSceneManager : MonoBehaviourPunCallbacks
{
    public void OnClickStart()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
        print("Start Initiated");
    }

    public override void OnConnectedToMaster()
    {
        print("Connected!");
        SceneManager.LoadScene("StartScene");
    }
}

