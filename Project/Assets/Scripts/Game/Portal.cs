using NUnit.Framework;
using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField]public GameObject[] spawnPoints = new GameObject[2];
    [SerializeField]public Camera[] cameras = new Camera[2];
    public float enterDuration = 3f;
    private float lastTouch = Time.time;
    private bool isInPortal = false;
    void Start()
    {
        
    }


    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isInPortal = true;
            lastTouch = Time.time;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isInPortal = false;
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (Time.time - lastTouch > enterDuration)
            {
                isInPortal = false;

            }
        }
    }

}
