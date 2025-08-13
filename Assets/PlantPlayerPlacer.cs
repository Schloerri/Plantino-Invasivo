using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;

public class PlantPlayerPlacer : NetworkBehaviour
{
    public GameObject motherPlantPrefab;
    public GameObject fangPlantPrefab;
    public GameObject fressPlantPrefab;

    public GameObject motherPlantGhostPrefab;
    public GameObject fangPlantGhostPrefab;
    public GameObject fressPlantGhostPrefab;

    public Button motherButton;
    public Button fangButton;
    public Button fressButton;

    private GameObject selectedGhost;
    private GameObject selectedPrefab; 
    private bool hasPlacedMother = false;


private RaycastHit2D lastValidHit;

void Start()
{
    if (!IsOwner)
    {
        enabled = false;
        return;
    }

    motherButton = GameObject.Find("MotherPlantButton")?.GetComponent<Button>();
    fangButton = GameObject.Find("FangpflanzeButton")?.GetComponent<Button>();
    fressButton = GameObject.Find("FresspflanzeButton")?.GetComponent<Button>();

    if (motherButton == null || fangButton == null || fressButton == null)
    {
        Debug.LogError("Button(s) konnten nicht gefunden werden!");
        return;
    }

    motherButton.onClick.AddListener(() =>
    {
        if (hasPlacedMother) return;
        SelectGhost(motherPlantGhostPrefab, motherPlantPrefab);
    });

    fangButton.onClick.AddListener(() =>
    {
        SelectGhost(fangPlantGhostPrefab, fangPlantPrefab);
    });

    fressButton.onClick.AddListener(() =>
    {
        SelectGhost(fressPlantGhostPrefab, fressPlantPrefab);
    });
}


void SelectGhost(GameObject ghostPrefab, GameObject realPrefab)
{
    if (selectedGhost != null)
    {
        Destroy(selectedGhost);
    }

    selectedGhost = Instantiate(ghostPrefab);
    selectedGhost.transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    selectedPrefab = realPrefab;

    if (selectedGhost == null)
        Debug.LogError("Ghost Prefab konnte nicht instanziert werden!");
}



void Update()
{
    if (!IsOwner) return;

    if (selectedGhost != null)
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        selectedGhost.transform.position = mousePos + Vector2.up * 40.0f;
        Debug.Log($"Ghost position: {mousePos}");

        var rend = selectedGhost.GetComponent<SpriteRenderer>();
        if (rend != null)
            rend.color = IsValidPosition() ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);
    }

    if (Input.GetMouseButtonDown(0) && selectedGhost != null && selectedPrefab != null)
    {
        if (IsValidPosition())
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Debug.Log("Platzierung gültig an Position: " + mousePos);
            PlacePlant(mousePos);
        }
        else
        {
            Debug.Log("Ungültige Platzierung!");
        }
    }
}



bool IsValidPosition()
{
    Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

    if (hit.collider != null)
    {
        if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Platform"))
        {
            lastValidHit = hit; // Speichere Treffer für Platzierung
            return true;
        }
    }
    else
    {
        Debug.Log("Raycast hit nichts");
    }

    return false;
}


 void PlacePlant(Vector2 _)
{
    if (selectedPrefab == motherPlantPrefab && hasPlacedMother)
        return;

    Vector2 spawnPosition = lastValidHit.point + Vector2.up * 40.0f;


    PlacePlantServerRpc(spawnPosition, selectedPrefab.name);

    if (selectedPrefab == motherPlantPrefab)
        hasPlacedMother = true;

    Destroy(selectedGhost);
    selectedGhost = null;
    selectedPrefab = null;
}


 [ServerRpc]
void PlacePlantServerRpc(Vector2 position, string prefabName, ServerRpcParams rpcParams = default)
{
    Debug.Log($"ServerRpc aufgerufen zum Spawnen von {prefabName} an {position}");
    GameObject prefabToSpawn = null;

    if (prefabName == motherPlantPrefab.name)
        prefabToSpawn = motherPlantPrefab;
    else if (prefabName == fangPlantPrefab.name)
        prefabToSpawn = fangPlantPrefab;
    else if (prefabName == fressPlantPrefab.name)
        prefabToSpawn = fressPlantPrefab;

    if (prefabToSpawn != null)
    {
        GameObject plant = Instantiate(prefabToSpawn, position, Quaternion.identity);
        var netObj = plant.GetComponent<NetworkObject>();
        if (netObj != null)
        {
            netObj.Spawn();
            Debug.Log("Netzwerkobjekt gespawnt");
        }
        else
        {
            Debug.LogError("Kein NetworkObject auf Prefab!");
        }
    }
    else
    {
        Debug.LogError("Prefab nicht gefunden für Namen: " + prefabName);
    }
}
}