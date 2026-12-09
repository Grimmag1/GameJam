using UnityEngine;

public class MovingWall : MonoBehaviour
{
    public Button[] buttons;
    public float distance = 10f;
    public float startDelay = 1f;
    public float speed = 4f;
    public Vector2 direction = Vector2.left;

    Rigidbody2D body;
    Vector2 startPos;
    float timer;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        startPos = body.position;
    }

    void FixedUpdate(){
        foreach (Button butt in buttons){
            if (!butt.pressed){
                return;
            }
        }
        timer += Time.fixedDeltaTime;
        if (timer < startDelay){
            return;
        }

        Vector2 target = startPos + direction.normalized*distance;
        body.MovePosition(Vector2.MoveTowards(body.position, target, speed*Time.fixedDeltaTime));
    }
}
