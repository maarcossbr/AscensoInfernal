
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuPausa : MonoBehaviour
{
    [Header("Panel de pausa")]
    [SerializeField] private GameObject panelPausa;

    [Header("Configuracion de accesibilidad")]
    [SerializeField] private PlayerMovement jugador;
    [SerializeField] private TMP_Text textoWallJump;

    private bool juegoPausado;

    private void Start()
    {
        Time.timeScale = 1f;
        juegoPausado = false;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        if (jugador == null)
            jugador = FindObjectOfType<PlayerMovement>();

        ActualizarTextoWallJump();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            AlternarPausa();
        }
    }

    public void AlternarPausa()
    {
        if (juegoPausado)
            Reanudar();
        else
            Pausar();
    }

    public void Pausar()
    {
        juegoPausado = true;
        Time.timeScale = 0f;

        if (panelPausa != null)
            panelPausa.SetActive(true);

        ActualizarTextoWallJump();
    }

    public void Reanudar()
    {
        juegoPausado = false;
        Time.timeScale = 1f;

        if (panelPausa != null)
            panelPausa.SetActive(false);
    }

    public void AlternarWallJumpAutomatico()
    {
        if (jugador == null)
        {
            Debug.LogWarning("MenuPausa: no se ha encontrado PlayerMovement.");
            return;
        }

        bool nuevoEstado = !jugador.WallJumpAutomatico;

        jugador.ConfigurarWallJumpAutomatico(nuevoEstado);

        ActualizarTextoWallJump();
    }

    private void ActualizarTextoWallJump()
    {
        if (textoWallJump == null || jugador == null)
            return;

        textoWallJump.text = jugador.WallJumpAutomatico
            ? "WALL JUMP AUTOMATICO: ACTIVADO"
            : "WALL JUMP AUTOMATICO: DESACTIVADO";
    }

    public void VolverAlMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu_Inicio");
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
