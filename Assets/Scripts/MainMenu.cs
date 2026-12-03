using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem; // Necesario para detectar el botón Este del mando y Escape

public class MainMenu : MonoBehaviour
{
    [Header("Paneles UI")]
    [SerializeField] private GameObject panelPrincipal;
    [SerializeField] private GameObject panelControles;
    [SerializeField] private GameObject panelSeleccionNiveles;

    [Header("Navegación con Mando (Primer botón de cada vista)")]
    [SerializeField] private GameObject primerBotonMenuPrincipal; // Ej: Button_Inicio
    [SerializeField] private GameObject primerBotonNiveles;       // Ej: Button_Nivel1
    [SerializeField] private GameObject primerBotonControles;     // Ej: Button_Tutorial o Button_CerrarControles

    [Header("Configuración de Niveles")]
    [SerializeField] private Button[] botonesNiveles;
    [SerializeField] private string escenaTutorial = "Tutorial_Level01";

    void Start()
    {
        if (panelPrincipal != null) panelPrincipal.SetActive(true);
        if (panelControles != null) panelControles.SetActive(false);
        if (panelSeleccionNiveles != null) panelSeleccionNiveles.SetActive(false);

        ActualizarBotonesNiveles();
        SeleccionarObjetoUI(primerBotonMenuPrincipal);
    }

    void Update()
    {
        // Detectar botón Este del mando (B en Xbox / Círculo en PS) o Escape en teclado
        bool pulsarAtrasMando = Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
        bool pulsarAtrasTeclado = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        if (pulsarAtrasMando || pulsarAtrasTeclado)
        {
            if (panelSeleccionNiveles != null && panelSeleccionNiveles.activeSelf)
            {
                CerrarSeleccionNiveles();
            }
            else if (panelControles != null && panelControles.activeSelf)
            {
                CerrarControles();
            }
        }
    }

    private void SeleccionarObjetoUI(GameObject boton)
    {
        if (EventSystem.current == null || boton == null) return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(boton);
    }

    public void ActualizarBotonesNiveles()
    {
        int nivelDesbloqueado = PlayerPrefs.GetInt("NivelDesbloqueado", 1);

        for (int i = 0; i < botonesNiveles.Length; i++)
        {
            if (botonesNiveles[i] != null)
            {
                botonesNiveles[i].interactable = (i + 1) <= nivelDesbloqueado;
            }
        }
    }

    // --- NAVEGACIÓN DE PANELES ---

    public void AbrirSeleccionNiveles()
    {
        ActualizarBotonesNiveles();
        if (panelPrincipal != null) panelPrincipal.SetActive(false);
        if (panelSeleccionNiveles != null) panelSeleccionNiveles.SetActive(true);
        SeleccionarObjetoUI(primerBotonNiveles);
    }

    public void CerrarSeleccionNiveles()
    {
        if (panelSeleccionNiveles != null) panelSeleccionNiveles.SetActive(false);
        if (panelPrincipal != null) panelPrincipal.SetActive(true);
        SeleccionarObjetoUI(primerBotonMenuPrincipal);
    }

    public void AbrirControles()
    {
        if (panelPrincipal != null) panelPrincipal.SetActive(false);
        if (panelControles != null) panelControles.SetActive(true);
        SeleccionarObjetoUI(primerBotonControles);
    }

    public void CerrarControles()
    {
        if (panelControles != null) panelControles.SetActive(false);
        if (panelPrincipal != null) panelPrincipal.SetActive(true);
        SeleccionarObjetoUI(primerBotonMenuPrincipal);
    }

    // --- CARGA DE ESCENAS ---

    public void CargarNivelPorNombre(string nombreEscena)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscena);
    }

    public void JugarTutorial()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaTutorial);
    }

    public void ReiniciarProgreso()
    {
        PlayerPrefs.DeleteKey("NivelDesbloqueado");
        PlayerPrefs.Save();
        ActualizarBotonesNiveles();
    }
}