using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ResultManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI emotionText;
    public TextMeshProUGUI feedbackText;

    public Image emotionImage;

    public Sprite goodMonkey;
    public Sprite sadMonkey;
    public Sprite angryMonkey;
    public Sprite normalMonkey;

    public GameObject statsPanel;
    public TextMeshProUGUI statsContentText;

    void Start()
    {
        ShowResult();

        if (statsPanel != null)
        {
            statsPanel.SetActive(false);
        }
    }

    void ShowResult()
    {
        scoreText.text = GameData.finalScore + " / " + GameData.totalQuestion;

        if (GameData.emotion == 0)
        {
            emotionText.text = "좋음";
            feedbackText.text = "도전적인 문제도 잘 해결했어요!";
            emotionImage.sprite = goodMonkey;
        }
        else if (GameData.emotion == 1)
        {
            emotionText.text = "슬픔";
            feedbackText.text = "천천히 끝까지 해낸 점이 좋아요.";
            emotionImage.sprite = sadMonkey;
        }
        else if (GameData.emotion == 2)
        {
            emotionText.text = "화남";
            feedbackText.text = "짧은 문제를 빠르게 풀어냈어요!";
            emotionImage.sprite = angryMonkey;
        }
        else
        {
            emotionText.text = "보통";
            feedbackText.text = "기본 문제를 차근차근 해결했어요.";
            emotionImage.sprite = normalMonkey;
        }
    }

    string GetEmotionName()
    {
        if (GameData.emotion == 0)
        {
            return "좋음";
        }
        else if (GameData.emotion == 1)
        {
            return "슬픔";
        }
        else if (GameData.emotion == 2)
        {
            return "화남";
        }
        else
        {
            return "보통";
        }
    }

    public void GoHome()
    {
        SceneManager.LoadScene("StartScene");
    }

    public void GoWrongRetry()
    {
        Debug.Log("오답 재풀이 버튼 클릭됨");
        SceneManager.LoadScene("WrongRetryScene");
    }

    public void OpenStats()
    {
        statsPanel.SetActive(true);
        ShowDayStats();
    }

    public void CloseStats()
    {
        statsPanel.SetActive(false);
    }

    public void ShowDayStats()
    {
        int correct = GameData.finalScore;
        int wrong = GameData.totalQuestion - GameData.finalScore;

        statsContentText.text =
            "Day\n\n" +
            "오늘의 감정 : " + GetEmotionName() + "\n" +
            "최종 점수 : " + GameData.finalScore + " / " + GameData.totalQuestion + "\n" +
            "정답 수 : " + correct + "\n" +
            "오답 수 : " + wrong;
    }

    public void ShowWeekStats()
    {
        statsContentText.text =
            "Week\n\n" +
            "이번 주 감정 통계\n\n" +
            "좋음 : 3회\n" +
            "보통 : 2회\n" +
            "슬픔 : 1회\n" +
            "화남 : 1회";
    }

    public void ShowMonthStats()
    {
        statsContentText.text =
            "Month\n\n" +
            "이번 달 감정 통계\n\n" +
            "좋음 : 10회\n" +
            "보통 : 8회\n" +
            "슬픔 : 4회\n" +
            "화남 : 3회";
    }
}