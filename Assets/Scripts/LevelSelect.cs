using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UIButton = UnityEngine.UI.Button;

public class LevelSelect : MonoBehaviour
{
    public UIButton buttonPrefab;
    public Transform container;
    public TMP_Text collectedLabel;
    public int firstLevelIndex = 2;

    void Start(){
        int count = SceneManager.sceneCountInBuildSettings;
        UIButton best = null;

        for (int i = firstLevelIndex; i<count; i++){
            int index = i;
            UIButton b = Instantiate(buttonPrefab, container);
            b.GetComponentInChildren<TMP_Text>().text = (index - firstLevelIndex + 1).ToString();
            
            bool interactable = index<=Save.Unlocked;
            b.interactable = interactable;
            
            b.onClick.AddListener(()=>LoadLevel(index));
            if(b.interactable){
                best = b;
            }
        }

        collectedLabel.text = "Coins collected: " + GameState.collected.Count;

        if (best != null){
            EventSystem.current.SetSelectedGameObject(best.gameObject);
        }
    }

    void LoadLevel(int index){
        GameState.ClearCheckpoint();
        SceneManager.LoadScene(index);
    }

    public void BackToMenu(){
        SceneManager.LoadScene(0);
    }
}
