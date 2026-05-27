using UnityEngine;
using System.Collections.Generic;

public class GameData : MonoBehaviour
{
    public static int emotion = 0;

    public static int difficulty = 0;

    public static int finalScore = 0;
    public static int totalQuestion = 10;

    public static List<int> wrongQuestionIndexes = new List<int>();

    public static void ResetWrongQuestions()
    {
        wrongQuestionIndexes.Clear();
    }

    public static void AddWrongQuestion(int index)
    {
        if (!wrongQuestionIndexes.Contains(index))
        {
            wrongQuestionIndexes.Add(index);
        }
    }
}