using UnityEngine;
using UnityEngine.SceneManagement;

public class QuizSceneManager : MonoBehaviour
{
    public void GoToHome()
    {
        SceneManager.LoadScene("StartScene");
    }

    public void OpenSetting()
    {
        Debug.Log("설정 버튼 클릭 ");
    }
}