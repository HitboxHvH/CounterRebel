using UnityEngine;

public class TimeManager : MonoBehaviour
{   
    /*TimeManager:
    ....
    */

    private float startTime;
    private int currentMinutes;
    private int currentSeconds;



    void Start()
    {
        startTime = Time.time;
    }


    void Update()
    {
        float elapsed = Time.time - startTime;
        currentMinutes = Mathf.FloorToInt(elapsed / 60);
        currentSeconds = Mathf.FloorToInt(elapsed % 60);

        // To do: передать currentMinutes / currentSeconds в TimerView
        // timerView?.ShowTime(currentMinutes, currentSeconds);
    }
}
