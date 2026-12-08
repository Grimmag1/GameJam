using UnityEngine;

public class Anvil : MonoBehaviour
{
    public bool hanging = false;
    public float fallGravity = 3f;
    
    Rigidbody2D body;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (hanging){
            body.gravityScale = 0f;
            body.linearVelocity = Vector2.zero;
            body.constraints = RigidbodyConstraints2D.FreezeAll;
        } else {
            body.gravityScale = fallGravity;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    public void SetHanging(bool value){
        hanging = value;
    }
}
