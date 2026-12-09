using System.Collections.Generic;
using UnityEngine;

public static class GameState
{
    public static HashSet<string> collected = new HashSet<string>();

    public static bool canVent = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState(){
        collected.Clear();
        canVent = false;
    }
}
