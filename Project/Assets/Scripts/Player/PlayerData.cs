using UnityEngine;

public class Keybinds
{

    public KeyCode up = KeyCode.Space;
    public KeyCode right = KeyCode.D;
    public KeyCode left = KeyCode.A;

}


public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance { get; private set; }
    public bool grounded = true;
    void Start()
    {
        // 1. Check if an instance already exists (e.g., if you return to Main Menu later)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Destroy the duplicate
            return;
        }

        // 2. Set this as the main instance and keep it alive across scenes
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    
    void Update()
    {
        
    }
}
