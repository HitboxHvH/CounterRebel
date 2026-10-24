using UnityEngine;

public class PauseManager : MonoBehaviour
{   
    /*PauseManager:
    ...
    */
    
    [Header("Ссылки:")]
    [Tooltip("Ссылка на индикатор")]
    [SerializeField] private PauseIndicator pauseIndicator;
    private bool isPaused = false;



    void Start()
    {   
        if (pauseIndicator == null) Debug.LogWarning($"PauseManager: Ссылка 'pauseIndicator' не действительна!");
        PauseOn();
    }


    public void TogglePause()
    {
        if (isPaused == true) 
        {
            PauseOff();
        }
        else 
        {
            PauseOn();
        }
    }


    private void PauseOn()
    {
        isPaused = true;
        Time.timeScale = 0f;
        //To do: Тут добавить выключение звука в сцене
        pauseIndicator?.ShowPaused();
        Debug.Log($"PauseManager: Игра стоит на паузе timeScale:{Time.timeScale}.");
    }

    private void PauseOff()
    {
        isPaused = false;
        Time.timeScale = 1f;
        //To do: Тут добавить включение звука в сцене
        pauseIndicator?.ShowPlaying();
        Debug.Log($"PauseManager: Игра продолжается timeScale:{Time.timeScale}.");
    }
}
