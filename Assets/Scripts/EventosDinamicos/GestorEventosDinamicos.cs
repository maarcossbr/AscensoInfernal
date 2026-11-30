
using UnityEngine;

public class GestorEventosDinamicos : MonoBehaviour
{
    [System.Serializable]
    private class ConfiguracionOleada
    {
        [Header("Activacion")]
        public float alturaActivacion = 30f;

        [Header("Generacion")]
        public float intervalo = 0.5f;
        public float velocidad = 9f;
        public int dano = 1;

        [Min(1)]
        public int cantidadMeteoritos = 8;
    }

    [Header("Referencias")]
    [SerializeField] private Transform jugador;
    [SerializeField] private GeneradorMeteoritos generador;
    [SerializeField] private Camara camara;

    [Header("Configuracion del terremoto")]
    [SerializeField] private float intensidadSacudida = 0.15f;
    [SerializeField] private float duracionSacudida = 0.45f;

    [Header("Retraso despues del terremoto")]
    [Min(0f)]
    [SerializeField] private float retrasoMeteoritos = 1f;

    [Header("Configuracion de oleadas")]
    [SerializeField]
    private ConfiguracionOleada[] oleadas =
    {
        new ConfiguracionOleada
        {
            alturaActivacion = 30f,
            intervalo = 0.5f,
            velocidad = 9f,
            dano = 1,
            cantidadMeteoritos = 8
        },

        new ConfiguracionOleada
        {
            alturaActivacion = 60f,
            intervalo = 0.35f,
            velocidad = 9f,
            dano = 1,
            cantidadMeteoritos = 12
        },

        new ConfiguracionOleada
        {
            alturaActivacion = 85f,
            intervalo = 0.25f,
            velocidad = 9f,
            dano = 1,
            cantidadMeteoritos = 16
        }
    };


    private int indiceOleadaEnCurso = -1;
    private int ultimaOleadaCompletada = -1;

    private void Update()
    {
        if (jugador == null || generador == null)
            return;

        // Esperar a que termine la oleada actual.
        if (indiceOleadaEnCurso != -1)
        {
            if (generador.OleadaEnCurso)
                return;

            if (generador.OleadaCompletada)
            {
                ultimaOleadaCompletada = indiceOleadaEnCurso;

                Debug.Log(
                    "GestorEventosDinamicos: Oleada "
                    + (indiceOleadaEnCurso + 1)
                    + " completada."
                );
            }

            indiceOleadaEnCurso = -1;
            return;
        }

        // Buscar la zona alcanzada por el jugador.
        int indice = -1;

        for (int i = 0; i < oleadas.Length; i++)
        {
            if (jugador.position.y >= oleadas[i].alturaActivacion)
                indice = i;
        }

        // No repetir oleadas ya completadas.
        if (indice == -1 || indice <= ultimaOleadaCompletada)
            return;

        ConfiguracionOleada configuracion = oleadas[indice];

        bool iniciada = generador.IniciarOleada(
            configuracion.cantidadMeteoritos,
            retrasoMeteoritos,
            configuracion.intervalo,
            configuracion.velocidad,
            configuracion.dano
        );

        if (!iniciada)
            return;

        indiceOleadaEnCurso = indice;

        // Activar el terremoto antes de la lluvia.
        if (camara != null)
        {
            camara.IniciarSacudida(
                intensidadSacudida,
                duracionSacudida
            );
        }

        Debug.Log(
            "GestorEventosDinamicos: Oleada "
            + (indice + 1) + " iniciada."
        );
    }
}
