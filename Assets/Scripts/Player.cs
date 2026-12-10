using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float jumpPower = 5f;
    public float slowJumpFactor = 0.75f;
    public LayerMask groundLayer;

    public float helium = 0f;
    public float heliumMax = 4f;
    public int item = 0;

    Rigidbody2D body;
    BoxCollider2D box;
    float moveInput;
    bool jumpPressed;

    public float pickupRadius = 0.8f;
    PickUp held;
    float facing = 1f;

    bool dead = false;

    public List<Collectible> pending = new List<Collectible>();

    public bool giveVentForTestingPurposes = false;

    void Start(){
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();

        if (GameState.CheckpointActive) {
            transform.position = GameState.checkpointPos;
        }

        #if UNITY_EDITOR
        if (giveVentForTestingPurposes){
            GameState.canVent=true;
        }
        #endif
    }

    void Update(){
        if (Time.timeScale == 0f){
            return;
        }

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame){
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        if (GameState.canVent && helium > 0f){
            if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame){
                helium = 0f;
            }
        }
        helium = helium - Time.deltaTime;
        if (helium < 0f){
            helium = 0f;
        }
    }

    void FixedUpdate(){
        Vector2 v = body.linearVelocity;
        v.x = moveInput * speed;

        if (helium <= 0f){
            body.gravityScale = 1f;
            if (item==1){
                v.x = moveInput * speed * 0.4f;
            }
            if (jumpPressed && IsGrounded() && item!=1){
                v.y=jumpPower * slowJumpFactor;
            }
        } else if (item == 1){
            body.gravityScale = 1f;
            if (jumpPressed && IsGrounded()){
                v.y = jumpPower;
            }
        } else if (item == 2){
            body.gravityScale = 0f;
            v.y = 0f;
        } else {
            body.gravityScale = 0f;
            v.y = v.y +6f * Time.fixedDeltaTime;
            if (v.y > 2.5f){
                v.y = 2.5f;
            }
        }

        jumpPressed = false;
        body.linearVelocity = v;
        
    }

    void OnMove(InputValue value){
        moveInput = value.Get<Vector2>().x;
        if (moveInput > 0.1f){
            facing = 1f;
        } else if (moveInput < -0.1f){
            facing = -1f;
        }
    }

    void OnJump(InputValue value){
        if (Time.timeScale == 0f){
            return;
        }
        if (value.isPressed) {
            jumpPressed = true;
        }
    }

    bool IsGrounded(){
        Vector2 center = new Vector2(box.bounds.center.x, box.bounds.min.y - 0.025f);
        Vector2 size = new Vector2(box.bounds.size.x * 0.9f, 0.05f);
        Collider2D hit = Physics2D.OverlapBox(center, size, 0f, groundLayer);
        
        if (hit==null){
            return false;
        } else {
            return true;
        }
    }

    public void Refill(){
        helium = heliumMax;
    }

    void OnInteract(InputValue value){
        if (Time.timeScale == 0f){
            return;
        }
        
        if (!value.isPressed) {
            return;
        }

        PickUp nearestItem = FindNearestItem();

        if (nearestItem != null){
            if (held != null){
                DropHeld();
            }
            held = nearestItem;
            held.PickUpItem();
            item = held.item;
        } else if (held != null) {
            DropHeld();
        }
    }

    void DropHeld(){
        float distance = (box.bounds.size.x + held.size.x) / 2f + 0.05f;
        float y = box.bounds.min.y + held.size.y / 2f + 0.02f;
        Vector3 dropPosition = new Vector3(transform.position.x + facing*distance, y, 0f);
        if (Physics2D.OverlapBox(dropPosition, held.size*0.95f, 0f, groundLayer)==null){
            held.Drop(dropPosition);
            held=null;
            item = 0;
            return;
        }

        dropPosition = new Vector3(transform.position.x - facing*distance, y, 0f);
        if (Physics2D.OverlapBox(dropPosition, held.size*0.95f, 0f, groundLayer)==null){
            held.Drop(dropPosition);
            held=null;
            item = 0;
            return;
        }
    }

    PickUp FindNearestItem(){
        Collider2D[] itemsInArea = Physics2D.OverlapCircleAll(transform.position, pickupRadius);
        PickUp bestItem = null;
        float bestDistance = 999f;

        foreach (Collider2D c_item in itemsInArea){
            PickUp p = c_item.GetComponent<PickUp>();
            if (p==null || p.isHeld){
                continue;
            }
            float distance = Vector2.Distance(transform.position, c_item.transform.position);
            if (distance < bestDistance){
                bestDistance = distance;
                bestItem = p;
            }
        }
        return bestItem;
    }

    void LateUpdate(){
        if (held !=null){
            held.transform.position = transform.position + new Vector3(0f, 0.8f, 0f);
        }
    }

    public void Die(){
        if (dead) {
            return;
        }
        dead = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BankCollectibles(){
        foreach (Collectible c in pending){
            GameState.collected.Add(c.id);
        }
        pending.Clear();
        Save.SaveCollected();
    }

    void OnGUI(){
        GUI.Label(new Rect(10,10,300,24), "Helium: "+ helium.ToString("0.0"));
        GUI.Label(new Rect(10,30,300,24), "Collected: " + (GameState.collected.Count + pending.Count));
    }
}
