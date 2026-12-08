using UnityEngine;

public class PickUp : MonoBehaviour
{
    public int item = 1;
    public bool isHeld = false;
    public Vector2 size;

    Rigidbody2D body;

    void Awake() {
        body = GetComponent<Rigidbody2D>();
        size = GetComponent<Collider2D>().bounds.size;
    }

    public void PickUpItem(){
        isHeld = true;
        body.linearVelocity = Vector2.zero;
        body.simulated = false;

        Anvil anvil = GetComponent<Anvil>();
        if (anvil != null) {
            anvil.SetHanging(false);
        }

        Stone stone = GetComponent<Stone>();
        if (stone != null) {
            stone.SetHanging(false);
        }
    }
    
    public void Drop(Vector3 position){
        isHeld = false;
        transform.position = position;
        body.simulated = true;
        body.linearVelocity = Vector2.zero;
    }
}
