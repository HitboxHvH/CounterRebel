using UnityEngine;
using TMPro;

public class TimerView : MonoBehaviour
{   
    /*TimerView
    Отображает текущее время миссии
    */

    private TextMeshProUGUI timerText;



    void Start()
    {
        timerText = GetComponent<TextMeshProUGUI>(); if (timerText == null) Debug.LogError($"TimerView: Компонент 'timerText' не найден!");
    }


    public void TimerUpdate(int currentMinutes, int currentSeconds)
    {
        if(timerText != null) timerText.text = $"{currentMinutes:00}:{currentSeconds:00}";
    }
}
