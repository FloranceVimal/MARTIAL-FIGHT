using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuManager : MonoBehaviour
{
    public void StartSinglePlayer()
    {
        PlayerPrefs.SetInt("IsSinglePlayer", 1);
        SceneManager.LoadScene("FightScene");
    }

    public void StartMultiplayer()
    {
        PlayerPrefs.SetInt("IsSinglePlayer", 0);
        SceneManager.LoadScene("FightScene");
    }
}