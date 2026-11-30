
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoresPage : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;
    
    void Start()
    {
        if (Data.Instance != null)
        {
            Data.Instance.LoadData();
            SetHighScoreText(Data.Instance.playerName, Data.Instance.highestScore);
        }
    }
    
    private void SetHighScoreText(string playerName, int points)
    {
        highScoreText.text = "";
        for (int c=0; c<Data.Instance.highScores.Count; c++)
        {
            highScoreText.text += Data.Instance.highScores[c].playerName + " - " + Data.Instance.highScores[c].score;
            if (c < Data.Instance.highScores.Count - 1)
            {
                highScoreText.text += "\n";
            }
        }
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene(0); // Scene: main
    }
}
