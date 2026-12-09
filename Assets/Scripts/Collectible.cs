using UnityEngine;

public class Collectible : MonoBehaviour
{
    public string id = "";
    public float followSpeed = 6f;
    bool taken = false;

    Transform target;
    Vector3 startPos;
    SpriteRenderer sprite;
    
    void Start(){
        startPos = transform.position;
        sprite = GetComponent<SpriteRenderer>();
        if (GameState.collected.Contains(id)){
            Color c = sprite.color;
            c.a = 0.3f;
            sprite.color = c;
            GetComponent<Collider2D>().enabled = false;
            enabled = false;
        }
    }

    void Update(){
        if (taken){
            Vector3 goal = target.position + new Vector3(-0.8f, 0.6f, 0f);
            transform.position = Vector3.Lerp(transform.position, goal, followSpeed*Time.deltaTime);
        } else {
            transform.position = startPos + new Vector3(0f, Mathf.Sin(Time.time*2f)*0.1f, 0f);
        }
    }

    void OnTriggerEnter2D(Collider2D other){
        if (taken) {
            return;
        }
        Player player = other.GetComponent<Player>();
        if (player == null){
            return;
        }

        taken = true;
        target = player.transform;
        player.pending.Add(this);
    }
}
