using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class CreatureSpawner : NetworkBehaviour
{
    public List<Transform> platformPoints = new List<Transform>();
    public GameObject creaturePrefab;

    public float minSpawnDelay = 5f;
    public float maxSpawnDelay = 30f;

    public override void OnNetworkSpawn()
    {
        Debug.Log($"Creature {gameObject.name} wurde erzeugt!");
        if (IsServer) // Nur der Host darf spawnen!
        {
            StartCoroutine(SpawnRoutine());
        }
    }

    IEnumerator SpawnRoutine()
    {
         Debug.Log($"SPawnroutine");
        while (true)
        {
            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(delay);
            TrySpawnCreature();
        }
    }

    void TrySpawnCreature()
    {
        Debug.Log($"Spawning Creature");
        if (platformPoints.Count == 0 || creaturePrefab == null) return;

        Transform randomPlatform = platformPoints[Random.Range(0, platformPoints.Count)];
        Vector3 spawnPosition = randomPlatform.position + Vector3.up * 1.5f;
        Debug.Log($"Spawning Creature at {spawnPosition}");
        Debug.DrawRay(spawnPosition, Vector3.down * 3f, Color.red, 5f);

        GameObject creature = Instantiate(creaturePrefab, spawnPosition, Quaternion.identity);
        creature.GetComponent<NetworkObject>().Spawn();
    }
}
