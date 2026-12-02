using UnityEngine;
using LaserHit2D;

public class ControladorNivelesTV : MonoBehaviour
{
    [Header("Prefabs de niveles en orden (Level-1, Level-2, ...)")]
    public GameObject[] prefabsNiveles;

    [Header("Contenedor donde se instancian los niveles (ej. MundoJuego)")]
    public Transform contenedorNiveles;

    [Header("Indice inicial (0 = Nivel 1)")]
    public int indiceNivelActual = 0;

    private GameObject instanciaNivelActual;

    void Start()
    {
        if (contenedorNiveles == null)
        {
            contenedorNiveles = transform;
        }

        CargarNivel(indiceNivelActual);
    }

    public void CargarNivel(int indice)
    {
        if (prefabsNiveles == null || prefabsNiveles.Length == 0)
        {
            Debug.LogError("ControladorNivelesTV: No hay prefabs asignados en prefabsNiveles.");
            return;
        }

        indiceNivelActual = Mathf.Clamp(indice, 0, prefabsNiveles.Length - 1);

        if (instanciaNivelActual != null)
        {
            Destroy(instanciaNivelActual);
            instanciaNivelActual = null;
        }

        instanciaNivelActual = Instantiate(prefabsNiveles[indiceNivelActual], contenedorNiveles);
        instanciaNivelActual.transform.localPosition = Vector3.zero;
        instanciaNivelActual.transform.localRotation = Quaternion.identity;

        Debug.Log($"Nivel cargado: {indiceNivelActual + 1} ({instanciaNivelActual.name})");
    }

    public void SiguienteNivel()
    {
        int siguiente = indiceNivelActual + 1;

        if (siguiente >= prefabsNiveles.Length)
        {
            Debug.Log("¡Todos los niveles completados! Reiniciando desde el Nivel 1.");
            siguiente = 0;
        }

        CargarNivel(siguiente);
    }

    public void ReiniciarNivelActual()
    {
        CargarNivel(indiceNivelActual);
    }
}