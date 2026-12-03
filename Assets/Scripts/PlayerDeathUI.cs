using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems; // Necesario para dar foco al botón con mando

[RequireComponent(typeof(PlayerHealth))]
public class PlayerDeathUI : MonoBehaviour
{
    [Header("Interfaz de muerte")]
    [SerializeField] private GameObject panelMuerte;

    [Header("Navegación con Mando")]
    [Tooltip("Primer botón que quedará seleccionado al morir (ej: Reintentar)")]
    [SerializeField] private GameObject primerBotonMuerte;

    private PlayerHealth health;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();

        if (panelMuerte != null)
            panelMuerte.SetActive(false);
    }

    private void OnEnable()
    {
        health.Died += MostrarMuerte;
    }

    private void OnDisable()
    {
        if (health != null)
            health.Died -= MostrarMuerte;
    }

    private void MostrarMuerte()
    {
        if (panelMuerte == null)
        {
            Debug.LogError("Falta asignar el panel de muerte.");
            return;
        }

        panelMuerte.SetActive(true);
        Time.timeScale = 0f;

        // Asignar foco al primer botón del panel de muerte
        if (EventSystem.current != null && primerBotonMuerte != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(primerBotonMuerte);
        }

        Debug.Log("Pantalla de muerte activada.");
    }

    // Reaparece en el ultimo checkpoint.
    public void Reintentar()
    {
        PlayerCheckpoint checkpoint =
            GetComponent<PlayerCheckpoint>();

        if (checkpoint != null && checkpoint.HasCheckpoint)
        {
            CheckpointRespawn.PrepararRespawn(
                SceneManager.GetActiveScene().name,
                checkpoint.LastCheckpointPosition,
                checkpoint.HealthAtCheckpoint,
                checkpoint.HasLavaState,
                checkpoint.LavaPositionAtCheckpoint,
                checkpoint.LavaSpeedAtCheckpoint,
                checkpoint.MineralesEnCheckpoint
            );
        }
        else
        {
            CheckpointRespawn.CancelarRespawn();
        }

        // Recuperamos el tiempo normal del juego.
        Time.timeScale = 1f;

        // La nueva instancia del gestor identificara la oleada
        // correspondiente a la posicion del checkpoint.
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    // Regresa al menu.
    public void VolverAlMenu()
    {
        CheckpointRespawn.CancelarRespawn();

        Time.timeScale = 1f;

        SceneManager.LoadScene("Menu_Inicio");
    }

    // Reinicia completamente el nivel.
    public void ReiniciarNivel()
    {
        CheckpointRespawn.CancelarRespawn();

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}