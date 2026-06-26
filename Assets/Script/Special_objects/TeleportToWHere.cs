using UnityEngine;
using TMPro;
using System.Collections;

public class TeleportToWHere : MonoBehaviour
{
    [Header("Teleport Settings")]
    public Transform startLocation;
    public Transform location1;
    /*Disable for now but may be used for future expansion
    public Transform location2;
    public Transform location3;
    */
    public float detectionRadius = 2.0f;
    public string playerTag = "Player";
    
    [Header("UI Settings")]
    public GameObject promptPanel1;
    public GameObject promptPanel2;
    public float messageDisplayTime = 5.0f;
    private GameObject player;
    private bool playerInRange = false;
    private bool showingPrompt = false;
    private bool waitingForInput = false;
    private int teleportCount = 0;

    public ParticleSystem magicCircle;
    public ParticleSystem magicShine;
    
    void Start()
    {
        if (promptPanel1 != null)
        {
            promptPanel1.SetActive(false);
        }
        if (promptPanel2 != null)
        {
            promptPanel2.SetActive(false);
        }
    }
    
    void Update()
    {
        CheckForPlayer();
        HandlePlayerInput();
    }
    
    //check if player is in range
    void CheckForPlayer()
    {
        if (!showingPrompt)
        {
            //use sphere cast to find player in range
            Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRadius);
            bool foundPlayer = false;
            
            foreach (Collider collider in colliders)
            {
                if (collider.CompareTag(playerTag))
                {
                    player = collider.gameObject;
                    foundPlayer = true;
                    
                    if (!playerInRange)
                    {
                        playerInRange = true;
                    }
                    break;
                }
            }
            
            if (!foundPlayer && playerInRange)
            {
                playerInRange = false;
            }
        }
    }
    
    //handle player input
    void HandlePlayerInput()
    {
        if (playerInRange)
        {
            //use to start teleport
            if (Input.GetKeyDown(KeyCode.E) && !showingPrompt)
            {
                ShowPrompt();
            }
        }
        
        if (waitingForInput)
        {
            //start at mainroom, so odd number is back to mainroom since the number start at 0. and even
            //number is go to different room
            if (teleportCount % 2 == 1)
            {
                //press Y confrim
                if (Input.GetKeyDown(KeyCode.Y))
                {
                    TeleportToStartLocation();
                    magicCircle.Play();
                    magicShine.Play();
                    HidePrompt();
                }
                //press N cancel
                else if (Input.GetKeyDown(KeyCode.N))
                {
                    HidePrompt();
                }
            }
            else
            {
                //old logic: use 1,2,3 keys to select room
                //current: only have room 1, so use Y to confirm
                //if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
                if (Input.GetKeyDown(KeyCode.Y))
                {
                    TeleportPlayer(1);
                    magicCircle.Play();
                    magicShine.Play();
                    HidePrompt();
                }
                /*Disable for now but may be used for future expansion
                else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
                {
                    TeleportPlayer(2);
                    magicCircle.Play();
                    magicShine.Play();
                    HidePrompt();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
                {
                    TeleportPlayer(3);
                    magicCircle.Play();
                    magicShine.Play();
                    HidePrompt();
                }
                */

                //press N cancel
                else if (Input.GetKeyDown(KeyCode.N))
                {
                    HidePrompt();
                }
            }
        }
    }
    
    //show teleport prompt
    void ShowPrompt()
    {
        if (promptPanel1 != null && promptPanel2 != null)
        {   
            if (teleportCount % 2 == 1)
            {
                promptPanel1.SetActive(false);
                promptPanel2.SetActive(true);
            }
            else
            {
                promptPanel1.SetActive(true);
                promptPanel2.SetActive(false);
            }
            showingPrompt = true;
            waitingForInput = true;
            StartCoroutine(AutoHidePrompt());
        }
    }
    
    //hide teleport prompt
    void HidePrompt()
    {
        if (promptPanel1 != null && promptPanel2 != null)
        {
            promptPanel1.SetActive(false);
            promptPanel2.SetActive(false);
            showingPrompt = false;
            waitingForInput = false;
        }
    }
    
    //coroutine to automatically hide the prompt
    IEnumerator AutoHidePrompt()
    {
        yield return new WaitForSeconds(messageDisplayTime);
        
        if (showingPrompt)
        {
            HidePrompt();
        }
    }
    
    //teleport the player to a specific room
    void TeleportPlayer(int roomNumber)
    {
        if (player != null)
        {
            teleportCount++;
            Transform targetTransform;
            switch (roomNumber)
            {
                case 1:
                    targetTransform = location1;
                    break;
                /*Disable for now but may be used for future expansion
                case 2:
                    targetTransform = location2;
                    break;
                case 3:
                    targetTransform = location3;
                    break;
                */
                default:
                    targetTransform = startLocation;
                    break;
            }

            if (targetTransform == null)
            {
                return;
            }
            Vector3 offset = player.transform.position - transform.position;
            player.transform.position = targetTransform.position + offset;
            transform.position = targetTransform.position;
        }
    }
    
    //teleport back to the starting location
    void TeleportToStartLocation()
    {
        if (player != null && startLocation != null)
        {
            teleportCount++;
            Vector3 offset = player.transform.position - transform.position;
            player.transform.position = startLocation.position + offset;
            transform.position = startLocation.position;
        }
    }
}
