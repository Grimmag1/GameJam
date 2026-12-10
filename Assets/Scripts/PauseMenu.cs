using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    public GameObject firstButton;
    bool paused;

    void Awake(){
        if (FindFirstObjectByType<EventSystem>() == null){
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            InputSystemUIInputModule module = eventSystem.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }
    }

    void Start(){
        SetPaused(false);
    }

    void Update(){
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame){
            SetPaused(!paused);
        }
    }

    public void SetPaused(bool value){
        paused = value;
        panel.SetActive(value);
        if (value){
            Time.timeScale = 0f;
        } else {
            Time.timeScale = 1f;
        }

        if (value){
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstButton);
        }
    }

    public void Resume(){
        SetPaused(false);
    }

    public void Restart(){
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ToLevelSelect(){
        Time.timeScale = 1f;
        GameState.ClearCheckpoint();
        SceneManager.LoadScene(1);
    }

    public void ToMenu(){
        Time.timeScale = 1f;
        GameState.ClearCheckpoint();
        SceneManager.LoadScene(0);
    }

    void OnDestroy(){
        Time.timeScale= 1f;
    }
}
