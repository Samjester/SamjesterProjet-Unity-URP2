using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject finalPanel;
    [SerializeField] private TextMeshProUGUI finalText;
    [SerializeField] private int totalPoints = 4;

    private int currentScore = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddPoint()
    {
        currentScore++;
        if (scoreText != null)
            scoreText.text = "Points : " + currentScore + " / " + totalPoints;
    }

    public void ShowFinalScore()
    {
        if (finalPanel != null)
            finalPanel.SetActive(true);
        if (finalText != null)
            finalText.text = "Diagnostic terminé !\n" 
                           + currentScore + " / " + totalPoints + " points";
    }
}