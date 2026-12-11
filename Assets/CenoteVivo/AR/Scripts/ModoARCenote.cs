using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.SceneManagement;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

/// <summary>
/// Controlador de la escena Modo AR.
/// Fuerza orientación vertical en AR (y restaura horizontal al regresar al menú),
/// y permite rotar (1 dedo) y escalar (pellizco con 2 dedos) el modelo del cenote.
/// </summary>
public sealed class ModoARCenote : MonoBehaviour
{
    public const string EscenaMenu = "CenoteVivo_Peces";

    [Header("Interfaz")]
    [Tooltip("Panel con la indicación de escaneo. Se oculta al detectar la imagen.")]
    public GameObject indicacionEscaneo;
    [Tooltip("Indicador sutil de gestos (rotar / escalar) visible cuando el cenote está activo.")]
    public GameObject ayudaGestos;
    [Tooltip("Botón para restablecer la escala y rotación del cenote.")]
    public GameObject botonRestablecer;
    [Tooltip("Contenedor de la interfaz que se ajusta al área segura de la pantalla.")]
    public RectTransform zonaSegura;

    [Header("Manipulación del modelo")]
    [Tooltip("Transform del modelo del cenote hijo del ImageTarget.")]
    public Transform modeloCenote;
    [Tooltip("Grados de giro horizontal al arrastrar a lo ancho de la pantalla.")]
    public float gradosGiroAncho = 260f;
    [Tooltip("Grados de inclinación vertical al arrastrar a lo ancho de la pantalla.")]
    public float gradosInclinacionAncho = 180f;
    [Tooltip("Inclinación máxima respecto a la vertical para mirar dentro del cenote sin voltearlo por completo.")]
    [Range(15f, 85f)] public float inclinacionMaxima = 75f;
    [Tooltip("Factor mínimo de escala respecto al tamaño inicial.")]
    public float factorEscalaMinimo = 0.25f;
    [Tooltip("Factor máximo de escala respecto al tamaño inicial.")]
    public float factorEscalaMaximo = 4.0f;

    Vector3 escalaBase = Vector3.one;
    Quaternion rotacionBase = Quaternion.identity;
    float factorEscala = 1f;
    bool modeloVisible;
    bool habiliteTouch;

    int conteoValidoAnterior;
    float distanciaAnterior;
    readonly HashSet<int> toquesSobreUI = new HashSet<int>();
    readonly List<Touch> toquesValidos = new List<Touch>(4);
    readonly List<RaycastResult> resultadosUI = new List<RaycastResult>(8);

    Rect ultimaZona; int ancho, alto;

    void Awake()
    {
        ActivarOrientacionVertical();
        if (modeloCenote)
        {
            escalaBase = modeloCenote.localScale;
            rotacionBase = modeloCenote.localRotation;
        }
    }

    void OnEnable()
    {
        ActivarOrientacionVertical();
        if (!EnhancedTouchSupport.enabled)
        {
            EnhancedTouchSupport.Enable();
            habiliteTouch = true;
        }
    }

    void OnDisable()
    {
        if (habiliteTouch && EnhancedTouchSupport.enabled)
        {
            EnhancedTouchSupport.Disable();
            habiliteTouch = false;
        }
        toquesSobreUI.Clear();
        conteoValidoAnterior = 0;
    }

    void OnDestroy() => RestaurarOrientacionMenu();

    void Start() => ActualizarVisibilidad(false);

    void Update()
    {
        if (ultimaZona != Screen.safeArea || ancho != Screen.width || alto != Screen.height)
            ActualizarZona();

        if (modeloVisible && modeloCenote)
            ProcesarGestos();
    }

    // Conectados a OnTargetFound / OnTargetLost del ImageTarget.
    public void ImagenDetectada() => ActualizarVisibilidad(true);

    public void ImagenPerdida()
    {
        ActualizarVisibilidad(false);
        conteoValidoAnterior = 0;
        toquesSobreUI.Clear();
    }

    public void RestablecerVista()
    {
        factorEscala = 1f;
        if (!modeloCenote) return;
        modeloCenote.localScale = escalaBase;
        modeloCenote.localRotation = rotacionBase;
    }

    public void VolverAlMenu()
    {
        RestaurarOrientacionMenu();
        SceneManager.LoadScene(EscenaMenu);
    }

    public void AplicarRotacion(float deltaXNorm, float deltaYNorm)
    {
        if (!modeloCenote) return;

        float dYaw = -deltaXNorm * gradosGiroAncho;
        float dPitch = deltaYNorm * gradosInclinacionAncho;

        Quaternion rot = modeloCenote.localRotation;
        if (Mathf.Abs(dYaw) > 0.0001f)
            rot = Quaternion.AngleAxis(dYaw, Vector3.up) * rot;

        if (Mathf.Abs(dPitch) > 0.0001f)
        {
            Vector3 ejeDerecha = ObtenerEjeDerechaLocal();
            Quaternion candidata = Quaternion.AngleAxis(dPitch, ejeDerecha) * rot;
            if (Vector3.Angle(Vector3.up, candidata * Vector3.up) <= inclinacionMaxima)
                rot = candidata;
        }

        modeloCenote.localRotation = rot;
    }

    public void AplicarEscala(float multiplicador)
    {
        if (!modeloCenote || multiplicador <= 0f) return;
        factorEscala = Mathf.Clamp(factorEscala * multiplicador, factorEscalaMinimo, factorEscalaMaximo);
        modeloCenote.localScale = escalaBase * factorEscala;
    }

    void ProcesarGestos()
    {
        var activos = Touch.activeTouches;
        toquesValidos.Clear();

        for (int i = 0; i < activos.Count; i++)
        {
            var t = activos[i];
            if (t.phase == TouchPhase.Began)
            {
                if (EstaSobreUI(t.screenPosition))
                    toquesSobreUI.Add(t.touchId);
                else
                    toquesSobreUI.Remove(t.touchId);
            }

            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                toquesSobreUI.Remove(t.touchId);
                continue;
            }

            if (!toquesSobreUI.Contains(t.touchId))
                toquesValidos.Add(t);
        }

        int n = toquesValidos.Count;
        if (n == 1)
        {
            var t = toquesValidos[0];
            if (conteoValidoAnterior == 1 && t.phase == TouchPhase.Moved)
            {
                float refDim = Mathf.Max(1f, Mathf.Min(Screen.width, Screen.height));
                AplicarRotacion(t.delta.x / refDim, t.delta.y / refDim);
            }
        }
        else if (n >= 2)
        {
            float dist = Vector2.Distance(toquesValidos[0].screenPosition, toquesValidos[1].screenPosition);
            if (conteoValidoAnterior >= 2 && distanciaAnterior > 10f && dist > 10f)
                AplicarEscala(dist / distanciaAnterior);
            distanciaAnterior = dist;
        }

        conteoValidoAnterior = n;
    }

    Vector3 ObtenerEjeDerechaLocal()
    {
        var cam = Camera.main;
        Transform padre = modeloCenote ? modeloCenote.parent : null;
        if (cam && padre)
        {
            Vector3 fwdLocal = padre.InverseTransformDirection(cam.transform.forward);
            fwdLocal.y = 0f;
            if (fwdLocal.sqrMagnitude > 0.001f)
                return Vector3.Cross(Vector3.up, fwdLocal.normalized).normalized;
        }
        return Vector3.right;
    }

    bool EstaSobreUI(Vector2 screenPos)
    {
        var es = EventSystem.current;
        if (!es) return false;
        resultadosUI.Clear();
        var data = new PointerEventData(es) { position = screenPos };
        es.RaycastAll(data, resultadosUI);
        return resultadosUI.Count > 0;
    }

    void ActualizarVisibilidad(bool detectado)
    {
        modeloVisible = detectado;
        if (indicacionEscaneo) indicacionEscaneo.SetActive(!detectado);
        if (ayudaGestos) ayudaGestos.SetActive(detectado);
        if (botonRestablecer) botonRestablecer.SetActive(detectado);
    }

    void ActualizarZona()
    {
        ultimaZona = Screen.safeArea; ancho = Screen.width; alto = Screen.height;
        if (!zonaSegura || ancho == 0 || alto == 0) return;
        zonaSegura.anchorMin = new Vector2(ultimaZona.xMin / ancho, ultimaZona.yMin / alto);
        zonaSegura.anchorMax = new Vector2(ultimaZona.xMax / ancho, ultimaZona.yMax / alto);
        zonaSegura.offsetMin = zonaSegura.offsetMax = Vector2.zero;
    }

    static void ActivarOrientacionVertical()
    {
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        Screen.orientation = ScreenOrientation.Portrait;
    }

    static void RestaurarOrientacionMenu()
    {
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = false;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
    }
}
