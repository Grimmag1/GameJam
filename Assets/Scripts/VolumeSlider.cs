using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    void Start()
    {
        Slider s = GetComponent<Slider>();
        s.value = Settings.Volume;
        s.onValueChanged.AddListener(OnChanged);
    }

    void OnChanged(float v){
        Settings.Volume = v;
    }
}
