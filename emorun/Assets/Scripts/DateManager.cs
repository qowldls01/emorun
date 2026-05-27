using UnityEngine;
using TMPro;
using System;

public class DateManager : MonoBehaviour
{
    public TextMeshProUGUI dateText;

    void Start()
    {
        DateTime now = DateTime.Now;

        string day = "";

        switch (now.DayOfWeek)
        {
            case DayOfWeek.Monday: day = "Mon"; break;
            case DayOfWeek.Tuesday: day = "Tue"; break;
            case DayOfWeek.Wednesday: day = "Wed"; break;
            case DayOfWeek.Thursday: day = "Thu"; break;
            case DayOfWeek.Friday: day = "Fri"; break;
            case DayOfWeek.Saturday: day = "Sat"; break;
            case DayOfWeek.Sunday: day = "Sun"; break;
        }

        string year = now.Year.ToString();
        string month = now.Month.ToString("D2");
        string date = now.Day.ToString("D2");

        dateText.text = year + "-" + month + "-" + date + "(" + day + ")";
    }
}