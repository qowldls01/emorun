using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneManager : MonoBehaviour
{
    public void GoToEmotionScene()
    {
        SceneManager.LoadScene("EmotionScene");
    }
}
