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
}
