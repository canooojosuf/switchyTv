using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using LaserHit2D;

public class LogicaSwitch : MonoBehaviour
{
    [Header("Referencias del Juego")]
    public MirrorRotator scriptDelEspejo;
    public ControladorNivelesTV controladorNiveles;

    [Header("Espejos del Nivel Actual (Automático)")]
    [SerializeField] private List<MirrorRotator> espejosEnNivel = new List<MirrorRotator>();
    [SerializeField] private int indiceEspejoActual = 0;

    [Header("Indicador Visual en Espejo Seleccionado")]
    public bool mostrarIndicadorSeleccion = true;
    public Color colorSeleccionado = Color.yellow;

    [Header("UI de Victoria y Derrota")]
    public GameObject panelVictoria;
    public GameObject panelDerrota;

    [Header("Tiempos (segundos)")]
    public float delaySiguienteNivel = 2f;
    public float delayReintentar = 2f;

    private bool yaGane = false;
    private bool yaPerdi = false;
    private bool transicionEnCurso = false;
    private Dictionary<MirrorRotator, Color> coloresOriginales = new Dictionary<MirrorRotator, Color>();

    void Start()
    {
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);

        Invoke(nameof(ActualizarEspejosDelNivel), 0.1f);
    }

    public void ActualizarEspejosDelNivel()
    {
        RestaurarColoresOriginales();
        espejosEnNivel.Clear();
        coloresOriginales.Clear();
        indiceEspejoActual = 0;

        MirrorRotator[] encontrados = FindObjectsOfType<MirrorRotator>();
        System.Array.Sort(encontrados, (a, b) => string.Compare(a.name, b.name));

        foreach (var espejo in encontrados)
        {
            if (espejo != null && espejo.gameObject.activeInHierarchy)
            {
                espejosEnNivel.Add(espejo);

                SpriteRenderer sr = espejo.GetComponentInChildren<SpriteRenderer>();
                if (sr != null && !coloresOriginales.ContainsKey(espejo))
                {
                    coloresOriginales.Add(espejo, sr.color);
                }
            }
        }

        if (espejosEnNivel.Count > 0)
        {
            SeleccionarEspejoPorIndice(0);
            Debug.Log($"Espejos activos en el nivel: {espejosEnNivel.Count}");
        }
        else
        {
            scriptDelEspejo = null;
            Debug.LogWarning("LogicaSwitch: No se encontraron espejos activos en el nivel.");
        }
    }

    private void SeleccionarEspejoPorIndice(int nuevoIndice)
    {
        if (espejosEnNivel.Count == 0) return;

        RestaurarColoresOriginales();

        indiceEspejoActual = ((nuevoIndice % espejosEnNivel.Count) + espejosEnNivel.Count) % espejosEnNivel.Count;
        scriptDelEspejo = espejosEnNivel[indiceEspejoActual];

        ResaltarEspejoSeleccionado();
        Debug.Log($"Espejo activo ({indiceEspejoActual + 1}/{espejosEnNivel.Count}): {scriptDelEspejo.name}");
    }

    private void ResaltarEspejoSeleccionado()
    {
        if (!mostrarIndicadorSeleccion || scriptDelEspejo == null) return;

        SpriteRenderer sr = scriptDelEspejo.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = colorSeleccionado;
        }
    }

    private void RestaurarColoresOriginales()
    {
        foreach (var par in coloresOriginales)
        {
            if (par.Key != null)
            {
                SpriteRenderer sr = par.Key.GetComponentInChildren<SpriteRenderer>();
                if (sr != null)
                {
                    sr.color = par.Value;
                }
            }
        }
    }

    public void SiguienteEspejo()
    {
        if (espejosEnNivel.Count == 0)
        {
            ActualizarEspejosDelNivel();
            if (espejosEnNivel.Count == 0) return;
        }

        SeleccionarEspejoPorIndice(indiceEspejoActual + 1);
    }

    public void PresionarBoton()
    {
        if (scriptDelEspejo == null)
        {
            ActualizarEspejosDelNivel();
        }

        if (scriptDelEspejo != null)
        {
            scriptDelEspejo.RotateMirror();
        }
        else
        {
            Debug.LogWarning("LogicaSwitch: No hay ningún MirrorRotator listo para rotar.");
        }
    }

    void VerificarObjetivosCompletados()
    {
        if (yaGane || yaPerdi || transicionEnCurso) return;

        LaserHit2D.LaserTarget[] objetivos = FindObjectsOfType<LaserHit2D.LaserTarget>();
        if (objetivos == null || objetivos.Length == 0) return;

        foreach (var objetivo in objetivos)
        {
            if (objetivo.gameObject.activeInHierarchy && !objetivo.EstaSiendoGolpeado)
            {
                // Falta al menos un objetivo por recibir su láser
                return;
            }
        }

        // Si llegó aquí, TODOS los LaserTarget activos están recibiendo su láser al mismo tiempo
        GanarJuego();
    }

    public void GanarJuego()
    {
        if (yaGane || yaPerdi || transicionEnCurso) return;

        yaGane = true;
        transicionEnCurso = true;

        if (panelVictoria != null) panelVictoria.SetActive(true);
        if (panelDerrota != null) panelDerrota.SetActive(false);

        Debug.Log("¡Nivel completado! Pasando al siguiente...");
        Invoke(nameof(CargarSiguienteNivel), delaySiguienteNivel);
    }

    void CargarSiguienteNivel()
    {
        if (panelVictoria != null) panelVictoria.SetActive(false);

        if (controladorNiveles != null)
        {
            controladorNiveles.SiguienteNivel();
        }

        Invoke(nameof(ActualizarEspejosDelNivel), 0.1f);

        yaGane = false;
        yaPerdi = false;
        transicionEnCurso = false;
    }

    public void PerderJuego()
    {
        if (yaGane || yaPerdi || transicionEnCurso) return;

        yaPerdi = true;
        transicionEnCurso = true;

        if (panelDerrota != null) panelDerrota.SetActive(true);
        if (panelVictoria != null) panelVictoria.SetActive(false);

        Debug.Log("¡Has perdido!");
        Invoke(nameof(ReiniciarNivel), delayReintentar);
    }

    void ReiniciarNivel()
    {
        if (panelDerrota != null) panelDerrota.SetActive(false);

        if (controladorNiveles != null)
        {
            controladorNiveles.ReiniciarNivelActual();
        }

        Invoke(nameof(ActualizarEspejosDelNivel), 0.1f);

        yaGane = false;
        yaPerdi = false;
        transicionEnCurso = false;
    }

    void Update()
    {
        VerificarObjetivosCompletados();

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.qKey.wasPressedThisFrame) SiguienteEspejo();
        if (keyboard.aKey.wasPressedThisFrame) PresionarBoton();
        if (keyboard.wKey.wasPressedThisFrame) GanarJuego();
        if (keyboard.lKey.wasPressedThisFrame) PerderJuego();
    }
}