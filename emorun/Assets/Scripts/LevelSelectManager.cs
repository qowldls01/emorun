using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    public void SelectBasic()
    {
        GameData.difficulty = 0;
        SceneManager.LoadScene("QuizScene");
    }

    public void SelectAdvanced()
    {
        GameData.difficulty = 1;
        SceneManager.LoadScene("QuizScene");
    }

    public void GoBack()
    {
        SceneManager.LoadScene("EmotionScene");
    }
}