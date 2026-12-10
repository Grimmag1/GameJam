using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    Animator anim;
    SpriteRenderer sr;
    Rigidbody2D body;
    Player player;

    bool fromHelium;

    void Awake(){
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        body = GetComponentInParent<Rigidbody2D>();
        player = GetComponentInParent<Player>();
    }

    void Update(){
        Vector2 v = body.linearVelocity;
        if (v.x > 0.1f){
            sr.flipX = false;
        } else if (v.x<-0.1f){
            sr.flipX = true;
        }

        bool grounded = player.IsGrounded();
        bool floating = player.helium > 0f && player.item == 0;
        bool hovering = player.helium > 0f && player.item == 2;

        if (grounded){
            fromHelium = false;
        } else if (floating){
            fromHelium = true;
        } else if (hovering){
            fromHelium = false;
        }

        bool airborne = !grounded && !floating && !hovering;
        bool falling = airborne && (fromHelium || v.y <=0.1f);
        bool jumping = airborne && !fromHelium && v.y>0.1f;

        anim.SetFloat("speed", Mathf.Abs(v.x));
        anim.SetBool("floating", floating);
        anim.SetBool("falling", falling);
        anim.SetBool("jumping", jumping);
    }
}
