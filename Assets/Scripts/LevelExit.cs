using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    public string nextScene = "";
    bool used = false;

    void OnTriggerEnter2D(Collider2D other) {
        if (used){
            return;
        }
        Player player = other.GetComponent<Player>();
        if (player==null){
            return;
        }
        used = true;
        player.BankCollectibles();
        LoadNext();
    }

    void LoadNext(){
        if (nextScene != ""){
            SceneManager.LoadScene(nextScene);
            return;
        }

        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings){
            next = 0;
        }

        Save.Unlock(next);

        SceneManager.LoadScene(next);
    }
}
