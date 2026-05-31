using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Timer Settings")]
    public float matchTime = 99f;
    public TextMeshProUGUI timerText;
    
    [Header("Win/Loss UI")]
    public TextMeshProUGUI centerText; 
    
    [Header("Players")]
    public Health player1Health;
    public Health player2Health;

    private bool matchActive = true;
    private bool isMatchOver = false;

    void Start()
    {
        centerText.gameObject.SetActive(false); 
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
    {
        SceneManager.LoadScene("MainMenu");
    }
        if (matchActive && matchTime > 0)
        {
            matchTime -= Time.deltaTime;
            timerText.text = Mathf.CeilToInt(matchTime).ToString();
            if (matchTime <= 0)
            {
                matchTime = 0;
                TimeUp();
            }
        }
        
        if (isMatchOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    private void TimeUp()
    {
        matchActive = false;         
        if (player1Health.currentHealth > player2Health.currentHealth)
        {
            EndMatch("TIME UP!\nPLAYER 1 WINS!");
        }
        else if (player2Health.currentHealth > player1Health.currentHealth)
        {
            EndMatch("TIME UP!\nPLAYER 2 WINS!");
        }
        else
        {
            EndMatch("TIME UP!\nDRAW!");
        }
    }

    public void Knockout(GameObject loser)
    {
        if (!matchActive) return; 
        matchActive = false; 
        
        if (loser.CompareTag("Player2"))
        {
            EndMatch("K.O!\nPLAYER 1 WINS!");
        }
        else
        {
            EndMatch("K.O!\nPLAYER 2 WINS!");
        }
    }

    private void EndMatch(string message)
    {
        centerText.text = message + "\n\nPress 'R' to Rematch";
        centerText.gameObject.SetActive(true);
        
        player1Health.StopAllCoroutines();
        player2Health.StopAllCoroutines();
        
        player1Health.GetComponent<Movement>().enabled = false;
        player2Health.GetComponent<Movement>().enabled = false;
        
        if (player1Health.GetComponent<ZombieAI>() != null) 
        {
            player1Health.GetComponent<ZombieAI>().enabled = false;
        }
        if (player2Health.GetComponent<ZombieAI>() != null) 
        {
            player2Health.GetComponent<ZombieAI>().enabled = false;
        }
        
        isMatchOver = true;
    }
}