using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI commentText;
    public TextMeshProUGUI[] answerTexts;

    public TextMeshProUGUI questionCountText;

    public GameObject nextButton;
    public GameObject submitButton;

    public Image reactionMonkeyImage;
    public Sprite goodMonkeySprite;
    public Sprite sadMonkeySprite;

    int currentIndex = 0;
    int totalQuestion = 10;

    int selectedAnswer = -1;
    int score = 0;

    int correctAnswer = 0;

    void Start()
    {
        currentIndex = 0;
        score = 0;
        selectedAnswer = -1;

        GameData.ResetWrongQuestions();

        nextButton.SetActive(true);
        submitButton.SetActive(false);

        SetQuestion();
        UpdateQuestionCount();
        UpdateButtonState();
    }

    void SetQuestion()
    {
        selectedAnswer = -1;

        int emotion = GameData.emotion;

        if (emotion == 0)
        {
            titleText.text = "심화 문제";
            commentText.text = "좋은 상태예요! 조금 더 도전해봐요.";

            if (currentIndex == 0)
            {
                questionText.text = "CPU의 역할로 가장 알맞은 것은 무엇인가요?";
                answerTexts[0].text = "데이터를 장기 보관한다";
                answerTexts[1].text = "명령을 해석하고 연산을 수행한다";
                answerTexts[2].text = "화면에 정보를 출력한다";
                answerTexts[3].text = "소리를 출력한다";
                correctAnswer = 1;
            }
            else if (currentIndex == 1)
            {
                questionText.text = "RAM의 특징으로 알맞은 것은?";
                answerTexts[0].text = "전원이 꺼지면 저장 내용이 사라질 수 있다";
                answerTexts[1].text = "데이터를 영구적으로 저장한다";
                answerTexts[2].text = "종이에 결과를 출력한다";
                answerTexts[3].text = "인터넷 주소를 변환한다";
                correctAnswer = 0;
            }
            else
            {
                questionText.text = "운영체제의 역할로 가장 알맞은 것은?";
                answerTexts[0].text = "하드웨어와 소프트웨어 자원을 관리한다";
                answerTexts[1].text = "모니터의 색만 조절한다";
                answerTexts[2].text = "마우스 디자인을 바꾼다";
                answerTexts[3].text = "책상 높이를 조절한다";
                correctAnswer = 0;
            }
        }
        else if (emotion == 1)
        {
            titleText.text = "쉬운 문제";
            commentText.text = "괜찮아요. 천천히 풀어도 돼요.";

            if (currentIndex == 0)
            {
                questionText.text = "마우스는 어떤 장치인가요?";
                answerTexts[0].text = "입력 장치";
                answerTexts[1].text = "출력 장치";
                answerTexts[2].text = "저장 장치";
                answerTexts[3].text = "처리 장치";
                correctAnswer = 0;
            }
            else if (currentIndex == 1)
            {
                questionText.text = "모니터는 어떤 장치인가요?";
                answerTexts[0].text = "입력 장치";
                answerTexts[1].text = "출력 장치";
                answerTexts[2].text = "저장 장치";
                answerTexts[3].text = "연산 장치";
                correctAnswer = 1;
            }
            else
            {
                questionText.text = "키보드는 어떤 장치인가요?";
                answerTexts[0].text = "입력 장치";
                answerTexts[1].text = "출력 장치";
                answerTexts[2].text = "저장 장치";
                answerTexts[3].text = "통신 장치";
                correctAnswer = 0;
            }
        }
        else if (emotion == 2)
        {
            titleText.text = "퀴즈 도전";
            commentText.text = "짧게 빠르게 풀어봐요!";

            if (currentIndex == 0)
            {
                questionText.text = "RAM은 무엇을 하는 장치인가요?";
                answerTexts[0].text = "임시 저장";
                answerTexts[1].text = "소리 출력";
                answerTexts[2].text = "그림 출력";
                answerTexts[3].text = "인터넷 연결";
                correctAnswer = 0;
            }
            else if (currentIndex == 1)
            {
                questionText.text = "CPU는 컴퓨터의 무엇에 해당할까요?";
                answerTexts[0].text = "두뇌";
                answerTexts[1].text = "눈";
                answerTexts[2].text = "손";
                answerTexts[3].text = "귀";
                correctAnswer = 0;
            }
            else
            {
                questionText.text = "USB는 주로 무엇을 연결할 때 사용하나요?";
                answerTexts[0].text = "외부 장치";
                answerTexts[1].text = "전구";
                answerTexts[2].text = "의자";
                answerTexts[3].text = "종이";
                correctAnswer = 0;
            }
        }
        else
        {
            if (GameData.difficulty == 0)
            {
                SetNormalBasicQuestion();
            }
            else
            {
                SetNormalAdvancedQuestion();
            }
        }
    }

    void SetNormalBasicQuestion()
    {
        titleText.text = "기본 문제";
        commentText.text = "기본부터 차근차근 가볼게요.";

        if (currentIndex == 0)
        {
            questionText.text = "키보드는 어떤 장치인가요?";
            answerTexts[0].text = "입력 장치";
            answerTexts[1].text = "출력 장치";
            answerTexts[2].text = "저장 장치";
            answerTexts[3].text = "연산 장치";
            correctAnswer = 0;
        }
        else if (currentIndex == 1)
        {
            questionText.text = "프린터는 어떤 장치인가요?";
            answerTexts[0].text = "입력 장치";
            answerTexts[1].text = "출력 장치";
            answerTexts[2].text = "처리 장치";
            answerTexts[3].text = "기억 장치";
            correctAnswer = 1;
        }
        else
        {
            questionText.text = "컴퓨터에서 데이터를 저장하는 장치는?";
            answerTexts[0].text = "저장 장치";
            answerTexts[1].text = "입력 장치";
            answerTexts[2].text = "출력 장치";
            answerTexts[3].text = "제어 장치";
            correctAnswer = 0;
        }
    }

    void SetNormalAdvancedQuestion()
    {
        titleText.text = "심화 문제";
        commentText.text = "좋아요. 기본보다 조금 더 생각해봐요.";

        if (currentIndex == 0)
        {
            questionText.text = "입력-처리-출력 과정에서 CPU가 주로 담당하는 단계는?";
            answerTexts[0].text = "입력";
            answerTexts[1].text = "처리";
            answerTexts[2].text = "출력";
            answerTexts[3].text = "저장만 담당";
            correctAnswer = 1;
        }
        else if (currentIndex == 1)
        {
            questionText.text = "저장 장치와 메모리의 차이로 가장 알맞은 것은?";
            answerTexts[0].text = "저장 장치는 장기 보관, 메모리는 작업 중 임시 저장";
            answerTexts[1].text = "둘은 완전히 같은 장치";
            answerTexts[2].text = "메모리는 종이에 출력하는 장치";
            answerTexts[3].text = "저장 장치는 화면을 보여주는 장치";
            correctAnswer = 0;
        }
        else
        {
            questionText.text = "운영체제가 필요한 이유로 가장 알맞은 것은?";
            answerTexts[0].text = "컴퓨터 자원과 프로그램 실행을 관리하기 위해";
            answerTexts[1].text = "컴퓨터 책상을 꾸미기 위해";
            answerTexts[2].text = "키보드 색을 바꾸기 위해";
            answerTexts[3].text = "마우스 무게를 줄이기 위해";
            correctAnswer = 0;
        }
    }

    public void SelectAnswer(int answerIndex)
    {
        selectedAnswer = answerIndex;
        Debug.Log("선택한 답: " + answerIndex);
    }

    void CheckAnswer()
    {
        if (selectedAnswer == -1)
        {
            Debug.Log("답을 선택하지 않았습니다.");
            GameData.AddWrongQuestion(currentIndex);

            if (reactionMonkeyImage != null)
            {
                reactionMonkeyImage.sprite = sadMonkeySprite;
            }

            return;
        }

        if (selectedAnswer == correctAnswer)
        {
            score++;
            Debug.Log("정답! 현재 점수: " + score);

            if (reactionMonkeyImage != null)
            {
                reactionMonkeyImage.sprite = goodMonkeySprite;
            }
        }
        else
        {
            GameData.AddWrongQuestion(currentIndex);
            Debug.Log("오답! 현재 점수: " + score);

            if (reactionMonkeyImage != null)
            {
                reactionMonkeyImage.sprite = sadMonkeySprite;
            }
        }
    }

    void UpdateQuestionCount()
    {
        questionCountText.text = (currentIndex + 1) + " / " + totalQuestion;
    }

    void UpdateButtonState()
    {
        if (currentIndex == totalQuestion - 1)
        {
            nextButton.SetActive(false);
            submitButton.SetActive(true);
        }
        else
        {
            nextButton.SetActive(true);
            submitButton.SetActive(false);
        }
    }

    public void NextQuestion()
    {
        CheckAnswer();

        if (currentIndex < totalQuestion - 1)
        {
            currentIndex++;

            SetQuestion();
            UpdateQuestionCount();
            UpdateButtonState();
        }
    }

    public void SubmitQuiz()
    {
        CheckAnswer();

        GameData.finalScore = score;
        GameData.totalQuestion = totalQuestion;

        SceneManager.LoadScene("ResultScene");
    }
}