using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MetaNivel : MonoBehaviour
{
    [Header("Progreso del Nivel")]
    [Tooltip("Pon 1 para Nivel1, 2 para Nivel2, etc. (Pon 0 si es el Tutorial para que no afecte)")]
    [SerializeField] private int numeroNivelActual = 1;

    [Header("Sistema de minerales")]
    [SerializeField] private GestorMinerales gestorMinerales;
    [SerializeField] private TMP_Text textoAviso;
    [SerializeField] private GameObject panelVictoria;

    [Header("Navegación con Mando")]
    [Tooltip("Primer botón que quedará seleccionado al abrir Panel_Victoria (ej: Siguiente Nivel)")]
    [SerializeField] private GameObject primerBotonVictoria;

    private bool nivelCompletado = false;
    private Coroutine avisoActual;

    private void Start()
    {
        if (panelVictoria != null) panelVictoria.SetActive(false);
        
        Time.timeScale = 1f;

        if (textoAviso != null)
            textoAviso.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (nivelCompletado || !other.CompareTag("Player"))
            return;

        if (gestorMinerales == null)
        {
            Debug.LogError("Falta asignar GestorMinerales.");
            return;
        }

        if (!gestorMinerales.TieneTodos)
        {
            int restantes = gestorMinerales.MineralesRestantes;

            if (textoAviso != null)
            {
                textoAviso.text = restantes == 1 
                    ? "Te falta 1 mineral" 
                    : $"Te faltan {restantes} minerales";

                textoAviso.gameObject.SetActive(true);

                if (avisoActual != null)
                    StopCoroutine(avisoActual);

                avisoActual = StartCoroutine(OcultarAviso());
            }

            return;
        }

        // Victoria
        nivelCompletado = true;
        DesbloquearSiguienteNivel();

        if (textoAviso != null)
            textoAviso.gameObject.SetActive(false);

        Time.timeScale = 0f;
        PanelFin();
    }

    private void DesbloquearSiguienteNivel()
    {
        if (numeroNivelActual > 0)
        {
            int nivelDesbloqueadoActual = PlayerPrefs.GetInt("NivelDesbloqueado", 1);
            int siguienteNivel = numeroNivelActual + 1;

            if (siguienteNivel > nivelDesbloqueadoActual)
            {
                PlayerPrefs.SetInt("NivelDesbloqueado", siguienteNivel);
                PlayerPrefs.Save();
            }
        }
    }

    private void PanelFin()
    {
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);

            // Asignar foco al primer botón del panel de victoria
            if (EventSystem.current != null && primerBotonVictoria != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(primerBotonVictoria);
            }
        }
    }

    private IEnumerator OcultarAviso()
    {
        yield return new WaitForSeconds(2f);

        if (textoAviso != null)
            textoAviso.gameObject.SetActive(false);

        avisoActual = null;
    }

    public void CargarSiguienteNivel()
    {
        Time.timeScale = 1f;

        int escenaActual = SceneManager.GetActiveScene().buildIndex;
        int siguienteEscena = escenaActual + 1;

        if (siguienteEscena < SceneManager.sceneCountInBuildSettings)
        {
            CheckpointRespawn.CancelarRespawn();
            SceneManager.LoadScene(siguienteEscena);
        }
        else
        {
            Debug.LogWarning("No hay un siguiente nivel configurado.");
        }
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        CheckpointRespawn.CancelarRespawn();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        CheckpointRespawn.CancelarRespawn();
        SceneManager.LoadScene("Menu_Inicio");
    }
}