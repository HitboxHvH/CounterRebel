using UnityEngine.Animations;
using UnityEngine;

public class PlayerUnitView : MonoBehaviour, IHoverable
{
    /*To do:
    Стоит сделать массив звуков ходьбы и бега чтобы звук не приедался
    */
    
    [Header("Настройки отображения:")]
    [Tooltip("Цвет ручного поворота")]
    [SerializeField] private Color manualColor = Color.green;
    [Tooltip("Цвет поворота подавления")]
    [SerializeField] private Color suppressionColor = Color.orange;
    private LineRenderer legsLineRenderer;
    private LineRenderer bodyLineRenderer;
    private Animator legsAnimator;
    private SpriteRenderer stopRenderer;
    private SpriteRenderer hoverRenderer;
    private RotationConstraint constraint;
    private int lastPathPointsCount;
    private int lastDrawnPointIndex;
    private bool isHovered;
    
    [Header("Настройки звука:")]
    [Tooltip("Звук бега")]
    [SerializeField] private AudioClip runningSound;
    [Tooltip("Звук ходьбы")]
    [SerializeField] private AudioClip walkingSound;
    private AudioSource legsAudioSource;



    void Awake()
    {
        bodyLineRenderer = GetComponent<LineRenderer>(); if (bodyLineRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'BodyLineRenderer' не найден!");
        
        Transform legsTransform = transform.Find("Legs");
        if (legsTransform == null)
        {
            Debug.LogWarning($"PlayerUnitController: Обьект {name}, дочерний обьект 'Legs' не найден!");
        }
        else
        {
            legsLineRenderer = legsTransform.GetComponent<LineRenderer>(); if (legsLineRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'LegsLineRenderer' не найден!");
            legsAnimator = legsTransform.GetComponent<Animator>(); if (legsAnimator == null) Debug.LogError($"PlayerUnitController: Обьект {name}, компонент 'LegsAnimator' не найден!"); 
            legsAudioSource = legsTransform.GetComponent<AudioSource>();
            if (legsAudioSource == null)
            {
                Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'LegsAudioSource' не найден!");
            }
            else
            {
                legsAudioSource.clip = walkingSound;
            }
        }

        Transform constraintTransform = transform.Find("RotationConstraint");
        if (constraintTransform == null)
        {
            Debug.LogWarning($"PlayerUnitController: Обьект {name}, дочерний обьект 'RotationConstraint' не найден!");
        }
        else
        {   
            hoverRenderer = constraintTransform.Find("HoverIndicator").GetComponent<SpriteRenderer>(); if (hoverRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'hoverRenderer' не найден!");
            stopRenderer = constraintTransform.Find("StopIndicator").GetComponent<SpriteRenderer>(); if (stopRenderer == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'stopRenderer' не найден!");
            constraint = constraintTransform.GetComponent<RotationConstraint>(); if (constraint == null) Debug.LogWarning($"PlayerUnitController: Обьект {name}, компонент 'constraint' не найден!");
        }
    }

    public void ShowHover()
    {
        
    }

    public void HideHover()
    {
        
    }
}
