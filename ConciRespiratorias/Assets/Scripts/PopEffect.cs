using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;

public class PopEffect : MonoBehaviour
{
    [Header("Pop In (aparecer)")]
    [Tooltip("Si está activo, hace el pop automáticamente cada vez que el objeto se activa.")]
    public bool playOnEnable = true;
    public float popInDuration = 0.35f;
    public float popInDelay = 0f;
    public Ease popInEase = Ease.OutBack;
    [Tooltip("Qué tanto se pasa del tamaño final antes de asentarse (solo con Back).")]
    public float popInOvershoot = 1.7f;

    [Header("Pop Out (desaparecer)")]
    public float popOutDuration = 0.25f;
    public Ease popOutEase = Ease.InBack;
    [Tooltip("Qué tanto crece antes de encogerse (solo con Back).")]
    public float popOutOvershoot = 1.7f;
    [Tooltip("Al terminar, destruye el objeto en vez de desactivarlo.")]
    public bool destroyOnHide = false;

    [Header("General")]
    [Tooltip("Que la animación ignore Time.timeScale (útil en menús con el juego en pausa).")]
    public bool useUnscaledTime = false;

    [Header("Eventos")]
    public UnityEvent onShown;
    public UnityEvent onHidden;

    Vector3 originalScale;
    Tween tween;
    bool hiding;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    void OnEnable()
    {
        hiding = false;
        if (playOnEnable)
            PlayIn();
    }

    void OnDisable()
    {
        tween?.Kill();
        hiding = false;
        // Deja la escala normal para que el objeto no quede diminuto en el editor
        transform.localScale = originalScale;
    }

    // ---------- API pública ----------

    /// <summary>Activa el objeto (si hace falta) y hace el pop de entrada.</summary>
    public void Show()
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true); // OnEnable hace el pop si playOnEnable está activo
            if (!playOnEnable) PlayIn();
        }
        else
        {
            hiding = false;
            PlayIn();
        }
    }

    /// <summary>Hace el pop de salida y, al terminar, desactiva (o destruye) el objeto.</summary>
    public void Hide()
    {
        if (!gameObject.activeInHierarchy || hiding) return;

        hiding = true;
        tween?.Kill();

        tween = transform.DOScale(Vector3.zero, popOutDuration)
            .SetEase(popOutEase, popOutOvershoot)
            .SetUpdate(useUnscaledTime)
            .OnComplete(() =>
            {
                hiding = false;
                onHidden?.Invoke();

                if (destroyOnHide) Destroy(gameObject);
                else gameObject.SetActive(false);
            });
    }

    // ---------- Interno ----------

    void PlayIn()
    {
        tween?.Kill();
        transform.localScale = Vector3.zero;

        tween = transform.DOScale(originalScale, popInDuration)
            .SetDelay(popInDelay)
            .SetEase(popInEase, popInOvershoot)
            .SetUpdate(useUnscaledTime)
            .OnComplete(() => onShown?.Invoke());
    }
}