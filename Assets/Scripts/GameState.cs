using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameState
{
    public static HashSet<string> collected = new HashSet<string>();

    public static bool canVent = false;

    public static bool hasCheckpoint;
    public static string checkpointScene;
    public static int checkpointIndex = -1;
    public static Vector3 checkpointPos;
    public static float wallTravelled;
    public static float wallSpeed;
    public static bool wallStarted;

    public static bool CheckpointActive {
        get {
            return hasCheckpoint && checkpointScene==SceneManager.GetActiveScene().name;
        }
    }

    public static void ClearCheckpoint(){
        hasCheckpoint = false;
        checkpointScene = "";
        checkpointIndex = -1;
        wallTravelled = 0f;
        wallSpeed = 0f;
        wallStarted = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState(){
        collected.Clear();
        canVent = false;
        ClearCheckpoint();
    }
}
