using UnityEngine;

public static class Settings
{
    public static float Volume {
        get {
            return PlayerPrefs.GetFloat("volume", 0.8f);
        }
        set {
            PlayerPrefs.SetFloat("volume", value);
            AudioListener.volume = value;
        }
    }

    public static event System.Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init(){
        AudioListener.volume = Volume;
    }
}
