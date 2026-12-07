using UnityEngine;
using Photon.Pun;
using Unity.Cinemachine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Threading.Tasks;


[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviourPunCallbacks
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;
    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private Animator animator;
    private bool reloading = false;

    [SerializeField] private CinemachineCamera cinemachineCamera;
    void Start()
    {
        animator = GetComponent<Animator>();
        hud = FindFirstObjectByType<HUDManager>();
        if (photonView.IsMine)
        {
            controller = GetComponent<CharacterController>();
        }
        
        
    }

    void Update()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Keeps the player snapped to the ground
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            cinemachineCamera = FindFirstObjectByType<CinemachineCamera>();
            Quaternion currentQuat = cinemachineCamera.State.GetFinalOrientation();
            Vector3 cameraEulerAngles = currentQuat.eulerAngles;
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cameraEulerAngles.y;

            // Smoothly rotate the player to face the target angle
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            // Move the player in the direction the camera is looking
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            if (Input.GetKey(KeyCode.LeftShift))
            {
                moveSpeed = 7.5f;
                controller.Move(moveDir.normalized * moveSpeed * Time.deltaTime);
                animator.SetFloat("Speed", 2);
            }
            else
            {
                moveSpeed = 5f;
                controller.Move(moveDir.normalized * moveSpeed * Time.deltaTime);
                animator.SetFloat("Speed", 1);
            }
        }

        if (direction == Vector3.zero)
        {
            animator.SetFloat("Speed", 0);
        }

        // Handle Jumping
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // Physics formula for jumping: v = sqrt(h * -2 * g)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Apply constant gravity over time
        velocity.y += gravity * Time.deltaTime;

        // Apply vertical movement (falling/jumping)
        controller.Move(velocity * Time.deltaTime);

        // Handling Shooting
        if (photonView.IsMine && Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (reloading == true) return;
            Shoot();
        }
        if (photonView.IsMine && Input.GetKeyUp(KeyCode.Mouse0))
        {
            animator.SetBool("Shooting", false);
        }
        if (photonView.IsMine && Input.GetKey(KeyCode.R))
        {
            reloading = true;
            Task.Delay(1500);
            ammoCount = 32;
            reloading = false;
            hud.UpdateAmmo(ammoCount, 32);
        }
    }

    [Header("Damage Values")]
    public float range = 100f;
    public float damage = 25f;
    private int ammoCount = 32;
    public HUDManager hud;
    /*void Shoot()
    {
        if (ammoCount > 0)
        {
            ammoCount -= 1;
            Debug.Log("Ammo Count: " + ammoCount);
            hud.UpdateAmmo(ammoCount, 32);
            Ray ray = cinemachineCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            Debug.DrawRay(ray.origin, ray.direction, Color.red, 100, true);
            RaycastHit hit;
            if (Physics.Raycast(ray.origin, ray.direction, out hit, range))
            {
                PhotonView targetPV = hit.collider.GetComponent<PhotonView>();
                if (targetPV != null && !targetPV.IsMine)
                {
                    targetPV.RPC("RPC_HandleDamageCalculation", targetPV.Owner, damage, hit.point);
                    Debug.Log("Hit: " + hit.transform.name);
                }
            }
            
        } 
    }*/
    void Shoot()
    {
        if (ammoCount <= 0) return;
        ammoCount -= 1;
        animator.SetBool("Shooting", true);

        if (hud != null)
        {
            hud.UpdateAmmo(ammoCount, 32);
        }
        else
        {
            Debug.LogWarning("HUD reference is missing on this script! Skipping UI update so the gun can still shoot.");
        }

        if (Camera.main == null)
        {
            Debug.LogError("Camera.main is missing!");
            return;
        }

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Debug.DrawRay(ray.origin, ray.direction * range, Color.red, 5f);

        RaycastHit hit;
        if (Physics.Raycast(ray.origin, ray.direction, out hit, range))
        {
            PhotonView targetPV = hit.collider.GetComponent<PhotonView>();
            PhotonView shooterPV = this.photonView;
            Debug.Log("Shooter Photon View is " + shooterPV.ViewID);
            if (targetPV != null && !targetPV.IsMine)
            {
                photonView.RPC("RPC_NetworkDamageRequest", RpcTarget.MasterClient, targetPV.ViewID, shooterPV.ViewID, damage);
                Debug.Log("Sent damage request for ViewID: " + targetPV.ViewID);
            }
        }
    }

    public float currentHealth = 100f;
    GameSceneManager _gm;
    [PunRPC]
    public void RPC_NetworkDamageRequest(int targetViewID, int shooterViewID, float damageAmount)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        PhotonView shooter = PhotonView.Find(shooterViewID);
        PhotonView target = PhotonView.Find(targetViewID);

        if (target != null)
        {
            target.RPC("RPC_ApplyAndSyncHealth", RpcTarget.All, damageAmount, shooterViewID, targetViewID);

            if (_gm == null)
            {
                _gm = FindFirstObjectByType<GameSceneManager>();
            }
            if (_gm != null)
            {
                string shooterName = shooter.Owner != null ? shooter.Owner.NickName : "Unknown Shooter";
                string targetName = target.Owner != null ? target.Owner.NickName : "Unknown Target";
                _gm.CallRpcSendMessageToAll($"{shooterName} hit {targetName}");
            }
        }
    }

    [PunRPC]
    public void RPC_ApplyAndSyncHealth(float damageAmount, int shooterViewID, int targetViewID)
    {
        currentHealth = currentHealth - damageAmount;

        if (photonView.IsMine && hud != null)
        {
            hud.UpdateHealth(currentHealth, 100f);
        }
        Debug.Log($"{gameObject.name} health updated to: {currentHealth}");

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die(shooterViewID, targetViewID);
        }
    }

    private void Die(int shooterViewID, int targetViewID)
    {
        if (_gm == null)
        {
            _gm = FindFirstObjectByType<GameSceneManager>();
        }

        PhotonView shooter = PhotonView.Find(shooterViewID);
        PhotonView target = PhotonView.Find(targetViewID);

        string shooterName = shooter.Owner != null ? shooter.Owner.NickName : "Unknown Shooter";
        string targetName = target.Owner != null ? target.Owner.NickName : "Unknown Target";

        PhotonNetwork.Destroy(target.gameObject);
        _gm.CallRpcPlayerDead();

        if (PhotonNetwork.IsMasterClient && _gm != null)
        {
            _gm.CallRpcSendMessageToAll($"{shooterName} has killed {targetName}");
        } 
    }

    
}