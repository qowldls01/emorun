using UnityEngine;
using UnityEngine.SceneManagement;

public class EmotionManager : MonoBehaviour
{
    public void SelectGood()
    {
        GameData.emotion = 0;
        GameData.difficulty = 1;
        SceneManager.LoadScene("QuizScene");
    }

    public void SelectSad()
    {
        GameData.emotion = 1;
        GameData.difficulty = 0;
        SceneManager.LoadScene("QuizScene");
    }

    public void SelectAngry()
    {
        GameData.emotion = 2;
        SceneManager.LoadScene("QuizScene");
    }

    public void SelectNormal()
    {
        GameData.emotion = 3;
        SceneManager.LoadScene("LevelSelectScene");
    }
}