using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
                //VARIABLES
    //Grabbables
    public GameObject[] ogGrabbableObjects;
    public GameObject[] availableObjects;
    public string[] inventoryObjects;
    public int objectPoolSize;
    // Post proccessing effects (Declaration)
    GameObject static_eff;
    // Misc
    public float gameTimer;
                //VOIDS
    void Start()
    {
        //Object management
        ogGrabbableObjects = GameObject.FindGameObjectsWithTag("Grabbable");
        objectPoolSize = ogGrabbableObjects.Length;
        availableObjects = new GameObject[objectPoolSize];
        inventoryObjects = new string[objectPoolSize];
        GameObject.Find("SpawnPoint").transform.position = GameObject.Find("player").transform.position;
        //UI
        SetLowerText("");
        //Misc
        gameTimer = 0f;
        //Post-processing effects initialization
        static_eff = GameObject.Find("static_effect");
        static_eff.GetComponent<UnityEngine.Video.VideoPlayer>().targetCameraAlpha = 0.02f;
        static_eff.GetComponent<UnityEngine.Video.VideoPlayer>().SetDirectAudioVolume(0, 0f);
    }

    void Update()
    {
        //Object management
        availableObjects = GameObject.FindGameObjectsWithTag("Grabbable");
        //Misc
        gameTimer += Time.deltaTime;
    }
    
    public bool LookForItem(string itemToLookFor) //Busca itemToLookFor en el array de inventario y devuelve true o false
    {                                             //en función de si lo encuentra
        bool found = false;
        for (int i = 0; i < inventoryObjects.Length; i++)
        {
            if (inventoryObjects[i] == itemToLookFor)
            {
                found = true;
                break;
            }
        }
        if (found == true)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public void SetLowerText(string input) //Ajusta el texto bajo la cruceta al input
    {
        GameObject.Find("belowCrossText").GetComponent<TextMeshProUGUI>().text = input;
    }

    public void SetStaticTeleport(float staticTime, string teleportTarget) //Teletransporta al jugador a la ubicacion de teleportTarget
    {                                                                      //La estática dura staticTime
        static_eff = GameObject.Find("static_effect");

        static_eff.GetComponent<UnityEngine.Video.VideoPlayer>().targetCameraAlpha = 1;
        static_eff.GetComponent<UnityEngine.Video.VideoPlayer>().SetDirectAudioVolume(0, 1);
        StartCoroutine(WaitTime(staticTime, teleportTarget));
    }
    IEnumerator WaitTime(float waitFor, string teleportTarget) //Corutina que completa la función de SetStaticTeleport
    {
        yield return new WaitForSeconds(waitFor);
        GameObject.Find("player").transform.position = GameObject.Find(teleportTarget).transform.position;
        static_eff.GetComponent<UnityEngine.Video.VideoPlayer>().targetCameraAlpha = 0.02f;
        static_eff.GetComponent<UnityEngine.Video.VideoPlayer>().SetDirectAudioVolume(0, 0f);
    }
    public void ExecuteActionBlock(string actionBlockName) //Almacena la función individual del objeto actionBlockName, se recibe de
    {                                                      //raycaster.cs principalmente
        Debug.Log("EnteredEAB" + ", " + actionBlockName);
        switch (actionBlockName)
        {
            case "lever":
                break;
            case "conditionObject":
                Destroy(GameObject.Find("fence"));
                break;
            case "TriggerZone":
                SetStaticTeleport(0.5f, "SpawnPoint");
                break;
            default:
                Debug.Log("Naming Error");
                break;
        }
    }
    
}

