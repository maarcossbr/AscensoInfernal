
using UnityEngine;
using UnityEngine.InputSystem;

public class PanelAyuda : MonoBehaviour
{
    [Header("Panel de ayuda")]
    [SerializeField] private GameObject panelAyuda;

    [Header("Configuracion")]
    [SerializeField] private Key teclaAyuda = Key.H;

    private void Start()
    {
        if (panelAyuda != null)
        {
            panelAyuda.SetActive(false);
        }
        else
        {
            Debug.LogWarning("PanelAyuda: no se ha asignado el panel.");
        }
    }

    private void Update()
    {
        if (Keyboard.current == null || panelAyuda == null)
            return;

        if (Keyboard.current[teclaAyuda].wasPressedThisFrame)
        {
            AlternarAyuda();
        }
    }

    public void AlternarAyuda()
    {
        if (panelAyuda != null)
        {
            panelAyuda.SetActive(!panelAyuda.activeSelf);
        }
    }

    public void OcultarAyuda()
    {
        if (panelAyuda != null)
        {
            panelAyuda.SetActive(false);
        }
    }
}
