using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
   [SerializeField] private UIDocument uiDocument;
    
   private float elapsedTime = 0f;
   
   public static bool gameOver;
   
   private int score = 0;
   
   public float scoreMultiplier = 10f;
   
   private Label scoreText;
   private Button restartButton;
   private bool restartReady;
    
   
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    void Start()
    {
        scoreText = uiDocument.rootVisualElement.Q<Label>("scoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        restartButton.style.display = DisplayStyle.None;

        restartButton.clicked += ReloadScene;
    }

    // Update is called once per frame
   
    void Update()
    {
        Scorekeeper();
    }


    private void Scorekeeper()
    {
        if (!gameOver)
        {
            elapsedTime += Time.deltaTime;
            score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
            scoreText.text = "Score: " + score;

        }
        else
        {
            RestartGame();
        }
    }

    private void RestartGame()
    {
        if(!restartReady)
        {
            restartButton.style.display = DisplayStyle.Flex;
            restartReady = true;
        }
    }

    private void ReloadScene()
    {
        gameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}


