using UnityEngine;

public static class Save
{
    public static int Unlocked {
        get {
            return PlayerPrefs.GetInt("unlocked", 2);
        }
    }
    public static bool HasProgress {
        get {
            return Unlocked > 2;
        }
    }
    public static void Unlock(int level){
        if (level > Unlocked){
            PlayerPrefs.SetInt("unlocked", level);
            PlayerPrefs.Save();
        }
    }

    public static void SaveCollected(){
        PlayerPrefs.SetString("collected", string.Join(";", GameState.collected));
        PlayerPrefs.Save();
    }

    public static void LoadCollected(){
        GameState.collected.Clear();
        string s = PlayerPrefs.GetString("collected","");
        if (s == ""){
            return;
        }
        foreach (string c in s.Split(';')){
            GameState.collected.Add(c);
        }
    }

    public static void ResetAll(){
        PlayerPrefs.DeleteKey("unlocked");
        PlayerPrefs.DeleteKey("collected");
        PlayerPrefs.Save();
        GameState.collected.Clear();
        GameState.ClearCheckpoint();
        PlayerPrefs.DeleteKey("vent");
        GameState.canVent = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void LoadOnStart(){
        LoadCollected();
        GameState.canVent = PlayerPrefs.GetInt("vent", 0)==1;
    }
}
