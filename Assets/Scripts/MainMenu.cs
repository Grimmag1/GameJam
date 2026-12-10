using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject settingsPanel;
    public GameObject continueButton;
    public GameObject firstMain;
    public GameObject firstSettings;

    void Start(){
        continueButton.SetActive(Save.HasProgress);
        ShowMain();
    }

    public void ShowMain(){
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstMain);
    }

    public void NewGame(){
        Save.ResetAll();
        SceneManager.LoadScene(2);
    }
    public void Continue(){
        SceneManager.LoadScene(1);
    }

    public void ShowSettings(){
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSettings);
    }
}
