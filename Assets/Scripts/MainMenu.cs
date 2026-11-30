using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Necesario para controlar los componentes Button

public class MainMenu : MonoBehaviour
{
    [Header("Paneles UI")]
    [SerializeField] private GameObject panelControles;
    [SerializeField] private GameObject panelSeleccionNiveles;

    [Header("Configuración de Niveles")]
    [Tooltip("Arrastra aquí los botones de Nivel 1, Nivel 2, etc. en orden")]
    [SerializeField] private Button[] botonesNiveles;
    [SerializeField] private string escenaTutorial = "Tutorial_Level01";

    void Start()
    {
        // Aseguramos que los paneles secundarios empiecen cerrados
        if (panelControles != null) panelControles.SetActive(false);
        if (panelSeleccionNiveles != null) panelSeleccionNiveles.SetActive(false);

        ActualizarBotonesNiveles();
    }

    // Actualiza qué botones se pueden pulsar según lo guardado en PlayerPrefs
    public void ActualizarBotonesNiveles()
    {
        // Por defecto, el nivel 1 siempre está desbloqueado
        int nivelDesbloqueado = PlayerPrefs.GetInt("NivelDesbloqueado", 1);

        for (int i = 0; i < botonesNiveles.Length; i++)
        {
            if (botonesNiveles[i] != null)
            {
                // i + 1 corresponde al número de nivel (ej: índice 0 es Nivel 1)
                botonesNiveles[i].interactable = (i + 1) <= nivelDesbloqueado;
            }
        }
    }

    // --- NAVEGACIÓN DE PANELES ---

    public void AbrirSeleccionNiveles()
    {
        ActualizarBotonesNiveles();
        if (panelSeleccionNiveles != null) panelSeleccionNiveles.SetActive(true);
    }

    public void CerrarSeleccionNiveles()
    {
        if (panelSeleccionNiveles != null) panelSeleccionNiveles.SetActive(false);
    }

    public void AbrirControles()
    {
        if (panelControles != null) panelControles.SetActive(true);
    }

    public void CerrarControles()
    {
        if (panelControles != null) panelControles.SetActive(false);
    }

    // --- CARGA DE ESCENAS ---

    // Llama a esta función desde cada botón de nivel pasando el nombre exacto de su escena
    public void CargarNivelPorNombre(string nombreEscena)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscena);
    }

    // Llama a esta función desde el botón dentro de Panel_Controles
    public void JugarTutorial()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaTutorial);
    }

    // --- UTILIDAD PARA PRUEBAS ---
    // Puedes asignarlo a un botón pequeño de "Reset Progreso" si quieres testear desde cero
    public void ReiniciarProgreso()
    {
        PlayerPrefs.DeleteKey("NivelDesbloqueado");
        PlayerPrefs.Save();
        ActualizarBotonesNiveles();
    }
}