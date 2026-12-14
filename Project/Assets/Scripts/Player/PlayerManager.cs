using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class PlayerManager : MonoBehaviour
{
    enum State
    {
        IsFree,
        IsWalled, //at wall 
        IsStunned, //dialog etc
        IsOcupied, // for misc stuff
    }


    State playerState;


    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        
    }




    public char GetMoveDir(bool flatDir)
    {

        if (rb.linearVelocity.sqrMagnitude < 0.01f) return '-';

        Vector2 moveDir = rb.linearVelocity.normalized;

        if (!flatDir && Mathf.Abs(moveDir.y) > Mathf.Abs(moveDir.x))
        {
            if (moveDir.y > 0.1f) return 'u';
            if (moveDir.y < -0.1f) return 'd';
        }

        if (moveDir.x > 0.1f) return 'r';
        if (moveDir.x < -0.1f) return 'l';

        return '-';
    }
}
