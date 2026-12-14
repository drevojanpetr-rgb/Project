using NUnit.Framework;
using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField]public GameObject[] spawnPoints = new GameObject[2];
    [SerializeField]public Camera[] cameras = new Camera[2];
    void Start()
    {
        
    }


    void Update()
    {
        
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

        }
    }
}
