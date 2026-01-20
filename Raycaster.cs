using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Raycaster : MonoBehaviour
{
    //Player references
    Camera playerCamera;
    Ray rayFromPlayer;
    RaycastHit hit;
    // Control values
    public float crosshairRayLength = 5f;
    //Misc references
    public GameObject gameManager;
    public GameObject currentTarget;
    void Start()
    {
        // Ref declaration
        playerCamera = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        rayFromPlayer = playerCamera.ScreenPointToRay(new Vector3(Screen.width/2, Screen.height/2, 0));
        //Abajo: rayo solo de visiblidad (no tiene uso, borrar al acabar)
        Debug.DrawRay(rayFromPlayer.origin, rayFromPlayer.direction * crosshairRayLength, Color.red);
        //Detecta si un objeto es grabbable o no y envía la información al GameManager (para el inventario)
        if(Physics.Raycast(rayFromPlayer, out hit, crosshairRayLength))
        {
            currentTarget = hit.collider.gameObject;

            if (Input.GetKey(KeyCode.E))
            {
                if (hit.collider.gameObject.tag == "Grabbable")
                {
                    for (int i = 0; i < gameManager.GetComponent<GameManager>().inventoryObjects.Length; i++)
                    {
                        if (gameManager.GetComponent<GameManager>().inventoryObjects[i] == null)
                        {
                            gameManager.GetComponent<GameManager>().inventoryObjects[i] = hit.collider.gameObject.name;
                            break;
                        }
                        Destroy(hit.collider.gameObject);
                    }
                }
                else if (hit.collider.gameObject.tag == "ActionBlock")
                {
                    gameManager.GetComponent<GameManager>().ExecuteActionBlock(hit.collider.gameObject.name);
                    hit.collider.gameObject.tag = "Triggered";
                }
            }
        }
        else
        {
            currentTarget = null;
        }
        //Lower text controller (to GameManager's SetLowerText)
        if(currentTarget != null)
        {
            if(currentTarget.tag == "Grabbable")
            {
                gameManager.GetComponent<GameManager>().SetLowerText("E to grab");
            }
            else if(currentTarget.tag == "ActionBlock")
            {
                gameManager.GetComponent<GameManager>().SetLowerText("E to interact");
            }
            else
            {
                gameManager.GetComponent<GameManager>().SetLowerText("");
            }
        }
        else
        {
            gameManager.GetComponent<GameManager>().SetLowerText("");
        }
    }
}
