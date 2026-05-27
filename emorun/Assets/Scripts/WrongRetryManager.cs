using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class WrongRetryManager : MonoBehaviour
{
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI[] answerTexts;
    public TextMeshProUGUI retryCountText;

    int retryIndex = 0;
    int currentOriginalQuestionIndex = 0;

    void Start()
    {
        retryIndex = 0;

        if (GameData.wrongQuestionIndexes.Count == 0)
        {
            ShowNoWrongQuestion();
        }
        else
        {
            ShowRetryQuestion();
        }
    }

    void ShowNoWrongQuestion()
    {
        questionText.text = "틀린 문제가 없어요!\n정말 잘했어요.";

        for (int i = 0; i < answerTexts.Length; i++)
        {
            answerTexts[i].text = "";
        }

        if (retryCountText != null)
        {
            retryCountText.text = "0 / 0";
        }
    }

    void ShowRetryQuestion()
    {
        currentOriginalQuestionIndex = GameData.wrongQuestionIndexes[retryIndex];

        if (retryCountText != null)
        {
            retryCountText.text = (retryIndex + 1) + " / " + GameData.wrongQuestionIndexes.Count;
        }

        SetQuestionByIndex(currentOriginalQuestionIndex);
    }

    void SetQuestionByIndex(int questionIndex)
    {
        int emotion = GameData.emotion;

        if (emotion == 0) // 좋음
        {
            if (questionIndex == 0)
            {
                questionText.text = "CPU의 역할은 무엇인가요?";
                answerTexts[0].text = "기억 장치";
                answerTexts[1].text = "연산과 제어";
                answerTexts[2].text = "입력 장치";
                answerTexts[3].text = "출력 장치";
            }
            else if (questionIndex == 1)
            {
                questionText.text = "RAM의 특징으로 알맞은 것은?";
                answerTexts[0].text = "임시 저장 장치";
                answerTexts[1].text = "영구 저장 장치";
                answerTexts[2].text = "출력 장치";
                answerTexts[3].text = "입력 장치";
            }
            else
            {
                questionText.text = "운영체제의 역할은 무엇인가요?";
                answerTexts[0].text = "하드웨어와 소프트웨어 관리";
                answerTexts[1].text = "인터넷 속도 증가";
                answerTexts[2].text = "모니터 밝기 조절";
                answerTexts[3].text = "마우스 색상 변경";
            }
        }
        else if (emotion == 1) // 슬픔
        {
            if (questionIndex == 0)
            {
                questionText.text = "마우스는 어떤 장치인가요?";
                answerTexts[0].text = "입력 장치";
                answerTexts[1].text = "출력 장치";
                answerTexts[2].text = "저장 장치";
                answerTexts[3].text = "처리 장치";
            }
            else if (questionIndex == 1)
            {
                questionText.text = "모니터는 어떤 장치인가요?";
                answerTexts[0].text = "입력 장치";
                answerTexts[1].text = "출력 장치";
                answerTexts[2].text = "저장 장치";
                answerTexts[3].text = "연산 장치";
            }
            else
            {
                questionText.text = "키보드는 어떤 장치인가요?";
                answerTexts[0].text = "입력 장치";
                answerTexts[1].text = "출력 장치";
                answerTexts[2].text = "저장 장치";
                answerTexts[3].text = "통신 장치";
            }
        }
        else if (emotion == 2) // 화남
        {
            if (questionIndex == 0)
            {
                questionText.text = "RAM은 무엇을 하는 장치인가요?";
                answerTexts[0].text = "임시 저장";
                answerTexts[1].text = "소리 출력";
                answerTexts[2].text = "그림 출력";
                answerTexts[3].text = "인터넷 연결";
            }
            else if (questionIndex == 1)
            {
                questionText.text = "CPU는 컴퓨터의 무엇에 해당할까요?";
                answerTexts[0].text = "두뇌";
                answerTexts[1].text = "눈";
                answerTexts[2].text = "손";
                answerTexts[3].text = "귀";
            }
            else
            {
                questionText.text = "USB는 주로 무엇을 연결할 때 사용하나요?";
                answerTexts[0].text = "외부 장치";
                answerTexts[1].text = "전구";
                answerTexts[2].text = "의자";
                answerTexts[3].text = "종이";
            }
        }
        else // 보통
        {
            if (questionIndex == 0)
            {
                questionText.text = "키보드는 어떤 장치인가요?";
                answerTexts[0].text = "입력 장치";
                answerTexts[1].text = "출력 장치";
                answerTexts[2].text = "저장 장치";
                answerTexts[3].text = "연산 장치";
            }
            else if (questionIndex == 1)
            {
                questionText.text = "프린터는 어떤 장치인가요?";
                answerTexts[0].text = "입력 장치";
                answerTexts[1].text = "출력 장치";
                answerTexts[2].text = "처리 장치";
                answerTexts[3].text = "기억 장치";
            }
            else
            {
                questionText.text = "컴퓨터에서 데이터를 저장하는 장치는?";
                answerTexts[0].text = "저장 장치";
                answerTexts[1].text = "입력 장치";
                answerTexts[2].text = "출력 장치";
                answerTexts[3].text = "제어 장치";
            }
        }
    }

    public void NextRetryQuestion()
    {
        if (GameData.wrongQuestionIndexes.Count == 0)
        {
            SceneManager.LoadScene("ResultScene");
            return;
        }

        retryIndex++;

        if (retryIndex >= GameData.wrongQuestionIndexes.Count)
        {
            Debug.Log("오답 재풀이 종료");
            SceneManager.LoadScene("ResultScene");
        }
        else
        {
            ShowRetryQuestion();
        }
    }
}