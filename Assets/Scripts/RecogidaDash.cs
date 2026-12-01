using UnityEngine;
using System.Collections;

public class RecogidaDash : MonoBehaviour{
    [Header("Mensaje al conseguir el dash")]
    [SerializeField] private GameObject textoDash;
    [SerializeField] private float duracionMensaje = 3f;

    private void Start()
    {
        if (textoDash != null)
            textoDash.SetActive(false);

        // Si el dash ya estaba guardado, no reaparece.
        if (CheckpointRespawn.DashGuardado())
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerMovement movimiento = other.GetComponent<PlayerMovement>();

        if (movimiento == null)
            return;

        // Desbloquear el dash.
        movimiento.DesbloquearDash();

        // Mostrar el mensaje.
        if (textoDash != null)
        {
            textoDash.SetActive(true);
            StartCoroutine(OcultarMensaje());
        }

        // Ocultar el objeto sin detener la corrutina.
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
            sprite.enabled = false;

        // Si no hay texto asignado, desactivar directamente.
        if (textoDash == null)
            gameObject.SetActive(false);

        Debug.Log("¡Dash desbloqueado!");
    }

    private IEnumerator OcultarMensaje()
    {
        yield return new WaitForSeconds(duracionMensaje);

        if (textoDash != null)
            textoDash.SetActive(false);

        gameObject.SetActive(false);
    }
}
