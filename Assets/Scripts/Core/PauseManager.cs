using UnityEngine;

public class PauseManager : MonoBehaviour
{   
    /*PauseManager:
    ...
    */

    private bool isPaused = false;



    void Start()
    {   
        //To do: Тут добавить получение ссылки на визуальную часть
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
        //To do: Тут добавить обновление визуала с null-guard
        Debug.Log($"PauseManager: Игра стоит на паузе timeScale:{Time.timeScale}.");
    }

    private void PauseOff()
    {
        isPaused = false;
        Time.timeScale = 1f;
        //To do: Тут добавить включение звука в сцене
        //To do: Тут добавить обновление визуала с null-guard
        Debug.Log($"PauseManager: Игра продолжается timeScale:{Time.timeScale}.");
    }
}
