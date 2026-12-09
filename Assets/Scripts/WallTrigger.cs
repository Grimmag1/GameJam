using UnityEngine;

public class WallTrigger : MonoBehaviour
{
    public MovingWall wall;
    public bool startWall = false;
    public float newSpeed = 0f;
    public FollowingCamera camera;
    bool used;

    void OnTriggerEnter2D(Collider2D other){
        if (used || other.GetComponent<Player>()==null){
            return;
        }
        used = true;
        if (camera != null){
            camera.enabled = true;
        }
        if (startWall){
            wall.Begin();
        }
        if (newSpeed > 0f){
            wall.SetSpeed(newSpeed);
        }
    }
}
