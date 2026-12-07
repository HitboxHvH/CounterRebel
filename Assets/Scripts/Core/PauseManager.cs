using UnityEngine;

public class PauseManager : MonoBehaviour
{   
    /*PauseManager:
    ...
    */
    
    [Header("Ссылки:")]
    [Tooltip("Ссылка на индикатор")]
    [SerializeField] private PauseIndicator pauseIndicator;
    public bool IsPaused { get; private set; }



    void Start()
    {   
        if (pauseIndicator == null) Debug.LogWarning($"PauseManager: Ссылка 'pauseIndicator' не действительна!");
        PauseOn();
    }


    public void TogglePause()
    {
        if (IsPaused == true) 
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
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        pauseIndicator?.ShowPaused();
        Debug.Log($"PauseManager: Игра стоит на паузе timeScale:{Time.timeScale}.");
    }

    private void PauseOff()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        pauseIndicator?.ShowPlaying();
        Debug.Log($"PauseManager: Игра продолжается timeScale:{Time.timeScale}.");
    }
}
