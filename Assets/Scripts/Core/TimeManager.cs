using UnityEngine;

public class TimeManager : MonoBehaviour
{   
    /*TimeManager:
    ....
    */

    [Header("Ссылки:")]
    [Tooltip("Ссылка на модуль UI")]
    [SerializeField] private TimerView timerView;
    private float startTime;
    private int currentMinutes;
    private int currentSeconds;



    void Start()
    {   
        if (timerView == null) Debug.LogWarning($"TimeManager: Ссылка 'timeview' не действительна!");
        startTime = Time.time;
    }


    void Update()
    {
        float elapsed = Time.time - startTime;
        currentMinutes = Mathf.FloorToInt(elapsed / 60);
        currentSeconds = Mathf.FloorToInt(elapsed % 60);
        timerView?.TimerUpdate(currentMinutes, currentSeconds);
    }
}
