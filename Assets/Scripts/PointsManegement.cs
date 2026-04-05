using TMPro;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.UI;

public class PointsManegement : MonoBehaviour
{
    public GameManeiger gameManager;
    public static PointsManegement Instance;
    public TextMeshProUGUI scoreText;
    public Text HighscoreText;

    int score = 0;
    

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        scoreText.text = score.ToString() + "POINTS";

    }

    private void Update()
    {
        if (scoreText)
        {
            scoreText.text = gameManager.score.ToString() + " points";
        }
        
    }

    public void AddPoint()
    {
        score++;
        scoreText.text = score.ToString() + "POINTS";
    }
}
