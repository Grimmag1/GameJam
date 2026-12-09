using UnityEngine;

public class MovingWall : MonoBehaviour
{
    public Button[] buttons;
    public float distance = 10f;
    public float startDelay = 1f;
    public float speed = 4f;
    public Vector2 direction = Vector2.left;
    public bool returnWhenReleased = false;
    public float returnDelay = 0f;

    Rigidbody2D body;
    Vector2 startPos;
    float timer;
    float travelled;
    float releaseTimer;

    public bool waitForStart = false;
    bool started;
    public float Travelled {get {return travelled;}}
    
    public void Begin(){
        started = true;
    }

    public void SetSpeed(float s){
        speed = s;
    }
    
    public bool Started{
        get {
            return started;
        }
    }

    public float Speed {
        get{
            return speed;
        }
    }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        startPos = body.position;
        if (GameState.CheckpointActive){
            travelled = GameState.wallTravelled;
            started = GameState.wallStarted;
            if(GameState.wallSpeed>0f){
                speed = GameState.wallSpeed;
            }
            body.position = startPos + direction.normalized * travelled;
        }
    }

    bool Triggered(){
        if (waitForStart && !started){
            return false;
        }
        if (buttons==null || buttons.Length == 0) {
            return true;
        }
        foreach (Button butt in buttons){
            if (!butt.pressed){
                return false;
            }
        }
        return true;
    }

    void FixedUpdate(){
        if (Triggered()){
            releaseTimer = 0f;
            timer += Time.fixedDeltaTime;
            if (timer < startDelay){
                return;
            }
            travelled = Mathf.Min(travelled + speed * Time.fixedDeltaTime, distance);
        } else {
            timer = 0f;
            if (!returnWhenReleased){
                return;
            }
            releaseTimer += Time.fixedDeltaTime;
            if (releaseTimer < returnDelay){
                return;
            }
            travelled = Mathf.Max(travelled - speed * Time.fixedDeltaTime,0f);
        }

        body.MovePosition(startPos + direction.normalized*travelled);
    }
}
