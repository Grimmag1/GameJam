using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float jumpPower = 5f;
    public LayerMask groundLayer;

    public float helium = 0f;
    public float heliumMax = 8f;

    Rigidbody2D body;
    BoxCollider2D box;
    float moveInput;
    bool jumpPressed;

    void Start(){
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
    }

    void Update(){
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame){
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
            v.x = moveInput * speed * 0.4f;
            if (jumpPressed && IsGrounded()){
                v.y = jumpPower;
            }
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
    }

    void OnJump(InputValue value){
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

    void OnGUI(){
        GUI.Label(new Rect(10,10,300,24), "Helium: "+ helium.ToString("0.0"));
    }
}
