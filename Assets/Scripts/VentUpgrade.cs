using UnityEngine;

public class VentUpgrade : MonoBehaviour
{
    public Sprite closedSprite;
    public Sprite openSprite;

    SpriteRenderer sr;

    void Awake(){
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        if (GameState.canVent){
            Open();
        } else {
            sr.sprite = closedSprite;
        }
    }

    void OnTriggerEnter2D(Collider2D other){
        Player player = other.GetComponent<Player>();
        if (player == null || GameState.canVent){
            return;
        }
        GameState.canVent = true;
        PlayerPrefs.SetInt("vent", 1);
        PlayerPrefs.Save();
        Open();
    }

    void Open(){
        sr.sprite = openSprite;
        GetComponent<Collider2D>().enabled = false;
    }
}
