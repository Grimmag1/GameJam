using UnityEngine;

public class Button : MonoBehaviour
{
    public bool heavy = false;
    public bool pressed = false;
    public Color idleColor = Color.gray;
    public Color pressedColor = Color.green;

    Collider2D collider;
    SpriteRenderer sprite;

    void Start(){
        collider = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate(){
        pressed = CheckPressed();
        if (pressed){
            sprite.color = pressedColor;
        } else {
            sprite.color = idleColor;
        }
    }

    bool CheckPressed(){
        Collider2D[] objects = Physics2D.OverlapBoxAll(collider.bounds.center, collider.bounds.size, 0f);
        foreach (Collider2D obj in objects){
            if (obj.GetComponent<Player>() != null){
                return true;
            }
            PickUp p = obj.GetComponent<PickUp>();
            if (p==null || p.isHeld) {
                continue;
            } else if (p.item ==1){
                return true;
            } else if (p.item == 2 && !heavy){
                return true;
            }
        }
        return false;
    }
}
