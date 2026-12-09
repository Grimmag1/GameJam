using UnityEngine;

public class Door : MonoBehaviour
{
    public Button[] buttons;
    public float openHeight = 3f;
    public float speed = 4f;

    Rigidbody2D body;
    Vector2 closedPos;
    Vector2 openPos;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        closedPos = body.position;
        openPos = closedPos + Vector2.up*openHeight;
    }

    void FixedUpdate(){
        bool allPressed = buttons.Length > 0;
        foreach (Button butt in buttons){
            if (!butt.pressed){
                allPressed = false;
                break;
            }
        }

        if (allPressed){
            body.MovePosition(Vector2.MoveTowards(body.position, openPos, speed*Time.fixedDeltaTime));
        } else {
            body.MovePosition(Vector2.MoveTowards(body.position, closedPos, speed*Time.fixedDeltaTime));
        }
    }
}
