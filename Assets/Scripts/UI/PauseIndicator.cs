using UnityEngine.UI;
using UnityEngine;

public class PauseIndicator : MonoBehaviour
{   
    /*PauseIndicator
    Отображает текущее состояние режима паузы
    */

    [Header("Настройки визуала:")]
    [Tooltip("Спрайт во время игры")]
    [SerializeField] private Sprite playingSprite;
    [Tooltip("Спрайт во время паузы")]
    [SerializeField] private Sprite pausedSprite;
    private Image image;



    void Awake()
    {
        image = GetComponent<Image>(); if (image == null) Debug.LogError($"PauseIndicator: Компонент 'image' не найден!");
    }


    public void ShowPlaying()
    {
        if (image == null) return; 
        image.sprite = playingSprite;
    }

    public void ShowPaused()
    {
        if (image == null) return; 
        image.sprite = pausedSprite;
    }
}
