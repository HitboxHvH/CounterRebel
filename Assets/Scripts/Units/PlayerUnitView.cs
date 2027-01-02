using UnityEngine.Animations;
using UnityEngine;

public class PlayerUnitView : MonoBehaviour, IHoverable
{
    /*PlayerUnitView:
    To do: Дописать комментарий
    */

    [Header("Настройки отображения:")]
    [Tooltip("Цвет ручного поворота")]
    [SerializeField] private Color manualColor = Color.green;
    [Tooltip("Цвет поворота подавления")]
    [SerializeField] private Color suppressionColor = Color.orange;
    private IUnitState unitState;
    private LineRenderer legsLineRenderer;
    private LineRenderer bodyLineRenderer;
    private Animator legsAnimator;
    private SpriteRenderer stopRenderer;
    private SpriteRenderer hoverRenderer;
    private RotationConstraint constraint;
    private int lastPathPointsCount;
    private int lastDrawnPointIndex;
    private bool isHovered;
    

    /*To do:
    Стоит сделать массив звуков ходьбы и бега чтобы звук не приедался
    */
    [Header("Настройки звука:")]
    [Tooltip("Звук бега")]
    [SerializeField] private AudioClip runningSound;
    [Tooltip("Звук ходьбы")]
    [SerializeField] private AudioClip walkingSound;
    private AudioSource legsAudioSource;



    void Awake()
    {
        unitState = GetComponent<IUnitState>(); if (unitState == null) Debug.LogError($"PlayerUnitController: Обьект {name}, компонент 'unitState' не найден!");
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
        isHovered = true;
        if (hoverRenderer == null || constraint == null) return;
        hoverRenderer.enabled = true;
        ConstraintUpdate();
    }

    public void HideHover()
    {
        isHovered = false;
        if (hoverRenderer == null || constraint == null) return;
        hoverRenderer.enabled = false;
        ConstraintUpdate();
    }

    private void ConstraintUpdate()
    {
        if (unitState == null) return;
        constraint.enabled = isHovered || unitState.IsStopped;
    }


    void LateUpdate()
    {
        UpdateMovementFeedback();
        UpdatePathVisual();
        UpdateRotateVisual();
        UpdateStopIndicator();
    }

    private void UpdateMovementFeedback()
    {
        /*To do:
        Сейчас играет анимация ходьбы и звук ходьбы,
        позже стоит добавить анимацию бега и звук бега
        */
        if (legsAudioSource == null || legsAnimator == null || unitState == null) return;

        legsAnimator.SetBool("IsWalking", unitState.IsMoving);

        if (unitState.IsMoving && !legsAudioSource.isPlaying)
        {
            legsAudioSource.Play();
        }
        else if (!unitState.IsMoving && legsAudioSource.isPlaying)
        {
            legsAudioSource.Stop();
        }
    }

    private void UpdatePathVisual()
    {
        if (legsLineRenderer == null || unitState == null) return;

        if (unitState.IsPathSet && !unitState.IsStopped && unitState.PathOrders.Count > 0 && unitState.CurrentPointIndex < unitState.PathOrders.Count)
        {
            int pointsToDraw = unitState.PathOrders.Count - unitState.CurrentPointIndex + 1;

            if (pointsToDraw != lastPathPointsCount || unitState.CurrentPointIndex != lastDrawnPointIndex || legsLineRenderer.positionCount != pointsToDraw)
            {
                legsLineRenderer.positionCount = pointsToDraw;
                for (int i = 1; i < pointsToDraw; i++)
                {
                    legsLineRenderer.SetPosition(i, unitState.PathOrders[unitState.CurrentPointIndex + i - 1].Position);
                }
                lastPathPointsCount = pointsToDraw;
                lastDrawnPointIndex = unitState.CurrentPointIndex;
            }

            legsLineRenderer.SetPosition(0, transform.position);
        }
        else if (!unitState.IsPathSet && unitState.PathOrders.Count == 0)
        {
            if (legsLineRenderer.positionCount != 0) legsLineRenderer.positionCount = 0;
        }
    }

    private void UpdateRotateVisual()
    {
        if (bodyLineRenderer == null || unitState == null) return;

        if (unitState.ManualRotateDirection is Vector2 manualDir)
        {
            if (bodyLineRenderer.positionCount == 0) bodyLineRenderer.positionCount = 2;
            bodyLineRenderer.SetPosition(0, transform.position);
            bodyLineRenderer.SetPosition(1, transform.position + (Vector3)manualDir);
            bodyLineRenderer.startColor = manualColor;
            bodyLineRenderer.endColor = manualColor;
        }
        else if (unitState.SuppressionRotateDirection is Vector2 suppressionDir)
        {
            if (bodyLineRenderer.positionCount == 0) bodyLineRenderer.positionCount = 2;
            bodyLineRenderer.SetPosition(0, transform.position);
            bodyLineRenderer.SetPosition(1, transform.position + (Vector3)suppressionDir);
            bodyLineRenderer.startColor = suppressionColor;
            bodyLineRenderer.endColor = suppressionColor;
        }
        else
        {
            if (bodyLineRenderer.positionCount != 0) bodyLineRenderer.positionCount = 0;
        }
    }

    private void UpdateStopIndicator()
    {
        //To do: Стоп индикатор сломался и некорректно поворачивается
        if (stopRenderer == null || constraint == null || unitState == null) return;
        stopRenderer.enabled = unitState.IsStopped;
        ConstraintUpdate();
    }
}
