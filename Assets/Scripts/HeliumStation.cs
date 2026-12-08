using UnityEngine;

public class HeliumStation : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other) {
        Player player = other.GetComponent<Player>();
        if (player !=null){
            player.Refill();
        }
    }
}
