using System.Collections.Generic;
using UnityEngine;

public class PortalManager : MonoBehaviour
{
    public static PortalManager Instance { get; private set; }

    [Header("Room Arrays (Assign Once Here)")]
    [SerializeField] private GameObject[] spawnPoints;
    [SerializeField] private Camera[] cameras;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void TeleportPlayer(GameObject player)
    {
        if (spawnPoints.Length == 0 || spawnPoints.Length != cameras.Length)
        {
            Debug.LogError("SpawnPoints and Cameras arrays must be non-empty and the exact same length!");
            return;
        }

        // 1. Gather all unvisited room indices from PlayerData
        List<int> availableIndices = new List<int>();
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (PlayerData.Instance == null || !PlayerData.Instance.visitedRoomIndices.Contains(i))
            {
                availableIndices.Add(i);
            }
        }

        // 2. Stop if every room has been visited in this life
        if (availableIndices.Count == 0)
        {
            Debug.Log("All rooms have been visited this life!");
            return;
        }

        // 3. Pick a random unvisited index
        int randomPick = availableIndices[Random.Range(0, availableIndices.Count)];

        // 4. Record visit and apply cooldown in PlayerData
        if (PlayerData.Instance != null)
        {
            PlayerData.Instance.visitedRoomIndices.Add(randomPick);
            PlayerData.Instance.isInPortal = false;
            PlayerData.Instance.portalCooldown = 1f;
        }

        // 5. Move player and zero out velocity
        player.transform.position = spawnPoints[randomPick].transform.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // 6. Enable the matching camera and disable the rest
        for (int i = 0; i < cameras.Length; i++)
        {
            if (cameras[i] != null)
            {
                cameras[i].gameObject.SetActive(i == randomPick);
            }
        }
    }
}