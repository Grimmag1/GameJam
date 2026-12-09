using UnityEngine;

public class VentUpgrade : MonoBehaviour
{
    Vector3 startPos;
    void Start()
    {
        if (GameState.canVent){
            Destroy(gameObject);
            return;
        }
        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos + new Vector3(0f, Mathf.Sin(Time.time * 2f)*0.1f, 0f);
    }

    void OnTriggerEnter2D(Collider2D other){
        Player player = other.GetComponent<Player>();
        if (player == null){
            return;
        }
        GameState.canVent = true;
        Destroy(gameObject);
    }
}
