using UnityEngine;

public class FollowingCamera : MonoBehaviour
{
    public Transform target;
    public float minX = 8f;
    public float maxX = 88f;
    public float smooth = 0.3f;
    float velocity;

    void Awake(){
        if (GameState.CheckpointActive){
            enabled = true;
            float x = Mathf.Clamp(GameState.checkpointPos.x, minX, maxX);
            transform.position = new Vector3(x, transform.position.y, transform.position.z);
        }
    }

    void LateUpdate(){
        if (target == null){
            return;
        }
        float goal = Mathf.Clamp(target.position.x, minX, maxX);
        float x = Mathf.SmoothDamp(target.position.x, goal, ref velocity, smooth);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
