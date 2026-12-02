using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LogicaJoystick : MonoBehaviour
{
    [System.Serializable]
    private struct EstadoInicialCubo
    {
        public Vector3 posicion;
        public Quaternion rotacion;
        public Vector3 escala;
    }

    [Header("Cubos para construir la pirámide (cubo1 .. cubo10)")]
    public List<Transform> cubos = new List<Transform>();
    [SerializeField] private int indiceCuboActual = 0;

    [Header("Ajuste a cuadrícula (Snap)")]
    [Tooltip("Tamaño del cubo / paso en X y Y (ej. 0.5 si la escala del cubo es 0.5)")]
    public float tamanoPaso = 0.5f;
    public bool usarSnapAlMover = true;
    public float velocidadMovimiento = 2f;

    [Header("Resaltado visual del cubo activo")]
    public bool resaltarCuboActivo = true;
    public Color colorActivo = Color.cyan;

    private Transform cuboSeleccionado;
    private Rigidbody rbActual;
    private Dictionary<Transform, EstadoInicialCubo> estadosIniciales = new Dictionary<Transform, EstadoInicialCubo>();
    private Dictionary<Renderer, Color> coloresOriginales = new Dictionary<Renderer, Color>();

    void Start()
    {
        if (cubos.Count == 0)
        {
            AutoCargarCubosPorNombre();
        }

        GuardarEstadoInicial();
        SeleccionarCubo(0);
    }

    private void AutoCargarCubosPorNombre()
    {
        GameObject[] todos = FindObjectsOfType<GameObject>();
        List<Transform> encontrados = new List<Transform>();

        foreach (var go in todos)
        {
            if (go.name.ToLower().StartsWith("cubo"))
            {
                encontrados.Add(go.transform);
            }
        }

        encontrados.Sort((a, b) => string.Compare(a.name, b.name, System.StringComparison.OrdinalIgnoreCase));
        cubos = encontrados;
    }

    private void GuardarEstadoInicial()
    {
        estadosIniciales.Clear();
        coloresOriginales.Clear();

        foreach (var cubo in cubos)
        {
            if (cubo == null) continue;

            if (!estadosIniciales.ContainsKey(cubo))
            {
                estadosIniciales.Add(cubo, new EstadoInicialCubo
                {
                    posicion = cubo.position,
                    rotacion = cubo.rotation,
                    escala = cubo.localScale
                });
            }

            Renderer rend = cubo.GetComponentInChildren<Renderer>();
            if (rend != null && rend.material != null && !coloresOriginales.ContainsKey(rend))
            {
                coloresOriginales.Add(rend, rend.material.color);
            }
        }
    }

    private void RestaurarColores()
    {
        foreach (var par in coloresOriginales)
        {
            if (par.Key != null && par.Key.material != null)
            {
                par.Key.material.color = par.Value;
            }
        }
    }

    // --- Reiniciar todos los cubos a su posición y estado inicial para el siguiente usuario ---
    public void ReiniciarCubos()
    {
        if (estadosIniciales.Count == 0)
        {
            GuardarEstadoInicial();
        }

        foreach (var par in estadosIniciales)
        {
            Transform cubo = par.Key;
            if (cubo == null) continue;

            Rigidbody rb = cubo.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            cubo.position = par.Value.posicion;
            cubo.rotation = par.Value.rotacion;
            cubo.localScale = par.Value.escala;
        }

        SeleccionarCubo(0);
        Debug.Log("Cubos reiniciados al estado inicial.");
    }

    public void SeleccionarCubo(int indice)
    {
        if (cubos == null || cubos.Count == 0) return;

        RestaurarColores();
        indiceCuboActual = ((indice % cubos.Count) + cubos.Count) % cubos.Count;
        cuboSeleccionado = cubos[indiceCuboActual];
        rbActual = cuboSeleccionado != null ? cuboSeleccionado.GetComponent<Rigidbody>() : null;

        if (resaltarCuboActivo && cuboSeleccionado != null)
        {
            Renderer rend = cuboSeleccionado.GetComponentInChildren<Renderer>();
            if (rend != null && rend.material != null)
            {
                rend.material.color = colorActivo;
            }
        }

        if (cuboSeleccionado != null)
        {
            Debug.Log($"Cubo seleccionado ({indiceCuboActual + 1}/{cubos.Count}): {cuboSeleccionado.name}");
        }
    }

    public void SiguienteCubo()
    {
        SeleccionarCubo(indiceCuboActual + 1);
    }

    private float AjustarValor(float valor)
    {
        if (!usarSnapAlMover || tamanoPaso <= 0.0001f) return valor;
        return Mathf.Round(valor / tamanoPaso) * tamanoPaso;
    }

    private void AplicarDesplazamiento(Vector3 delta)
    {
        if (cuboSeleccionado == null) return;

        Vector3 nuevaPos = cuboSeleccionado.position + delta;
        if (usarSnapAlMover)
        {
            nuevaPos.x = AjustarValor(nuevaPos.x);
            nuevaPos.y = AjustarValor(nuevaPos.y);
            nuevaPos.z = AjustarValor(nuevaPos.z);
        }

        if (rbActual != null && rbActual.isKinematic)
        {
            rbActual.MovePosition(nuevaPos);
        }
        else
        {
            cuboSeleccionado.position = nuevaPos;
        }
    }

    // --- Botones / clics en X y en Y ---
    public void MoverXPositivo() => AplicarDesplazamiento(new Vector3(tamanoPaso, 0f, 0f));
    public void MoverXNegativo() => AplicarDesplazamiento(new Vector3(-tamanoPaso, 0f, 0f));
    public void MoverYPositivo() => AplicarDesplazamiento(new Vector3(0f, tamanoPaso, 0f));
    public void MoverYNegativo() => AplicarDesplazamiento(new Vector3(0f, -tamanoPaso, 0f));

    // Subir / saltar un nivel de altura para ir colocando arriba
    public void SaltarCubo()
    {
        AplicarDesplazamiento(new Vector3(0f, tamanoPaso, 0f));
    }

    // Cuadra el cubo actual exacto a la grilla sin moverlo de fila/columna
    public void AlinearEnCuadricula()
    {
        AplicarDesplazamiento(Vector3.zero);
    }

    // Movimiento continuo con joystick (x = X, y = Z)
    public void MoverCubo(Vector2 direccionJoystick)
    {
        if (cuboSeleccionado == null) return;

        Vector3 movimiento = new Vector3(direccionJoystick.x, 0f, direccionJoystick.y) * velocidadMovimiento * Time.deltaTime;
        cuboSeleccionado.position += movimiento;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.bKey.wasPressedThisFrame) SiguienteCubo();
        if (keyboard.spaceKey.wasPressedThisFrame) SaltarCubo();
        if (keyboard.cKey.wasPressedThisFrame) AlinearEnCuadricula();
        if (keyboard.rKey.wasPressedThisFrame) ReiniciarCubos();

        if (keyboard.rightArrowKey.wasPressedThisFrame) MoverXPositivo();
        if (keyboard.leftArrowKey.wasPressedThisFrame) MoverXNegativo();
        if (keyboard.upArrowKey.wasPressedThisFrame) MoverYPositivo();
        if (keyboard.downArrowKey.wasPressedThisFrame) MoverYNegativo();
    }
}