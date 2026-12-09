using UnityEngine;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{
    public MovingWall wall;
    public float wallLead = 4f;
    public int index = 0;

    void OnTriggerEnter2D(Collider2D other){
        if (other.GetComponent<Player>() == null){
            return;
        }
        if (GameState.CheckpointActive && index <= GameState.checkpointIndex){
            return;
        }

        GameState.hasCheckpoint = true;
        GameState.checkpointScene = SceneManager.GetActiveScene().name;
        GameState.checkpointIndex = index;
        GameState.checkpointPos = transform.position;
        GameState.wallTravelled = Mathf.Max(wall.Travelled - wallLead, 0f);
        GameState.wallStarted = wall.Started;
        GameState.wallSpeed = wall.Speed;
    }
}
