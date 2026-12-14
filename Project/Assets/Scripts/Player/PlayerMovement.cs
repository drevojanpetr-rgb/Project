using Unity.VisualScripting;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerData playerData;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerData = PlayerData.Instance;
    }


    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            playerData.grounded = true;
        }
    }

}
