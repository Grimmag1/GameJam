using UnityEngine;

public class SizeableObjects : MonoBehaviour
{
    public Vector2 size = new Vector2(1f, 3f);
    public SpriteRenderer visual;
    public float visualHeight = 1f;
    public Vector2 colliderOffset = Vector2.zero;

    void Awake(){
        Apply();
    }

    void OnValidate(){
        Apply();
    }

    void Apply(){
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box != null) {
            box.size = size;
            box.offset = colliderOffset;
        }
        if (visual != null){
            visual.size = new Vector2(size.x, visualHeight);
        }
    }
}
