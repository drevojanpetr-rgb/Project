using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class KeybindData
{
    public Key up = Key.Space;
    public Key right = Key.D;
    public Key left = Key.A;
}

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance { get; private set; }
    public KeybindData keybindData = new KeybindData();
    public bool grounded = false;
    public bool isInPortal = false;
    public float portalCooldown = 0f;

    // Tracks room indices visited during the current life
    public List<int> visitedRoomIndices = new List<int>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (portalCooldown > 0f)
        {
            portalCooldown -= Time.deltaTime;
        }
    }

    // Call this from your player health/death script when the player dies
    public void ResetVisitedRooms()
    {
        visitedRoomIndices.Clear();
    }
}