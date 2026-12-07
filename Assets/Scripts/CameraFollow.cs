using UnityEngine;
using Photon.Pun;
using Unity.Cinemachine;

public class CameraSetup : MonoBehaviourPunCallbacks
{
    [SerializeField] private CinemachineCamera cinemachineCamera;

    
    private void Start()
    {

        if (photonView.IsMine)
        {
            if (cinemachineCamera == null)
            {
                cinemachineCamera = FindFirstObjectByType<CinemachineCamera>();
            }
            if (cinemachineCamera != null)
            {
                cinemachineCamera.Target.TrackingTarget = transform;  
            }
        }
    }
}
