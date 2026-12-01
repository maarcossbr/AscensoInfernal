using UnityEngine;
using System.Collections;

public class RecogidaDobleSalto : MonoBehaviour
{
    [Header("Mensaje al conseguir el doble salto")]
    [SerializeField] private GameObject textoDobleSalto;
    [SerializeField] private float duracionMensaje = 3f;

    private void Start()
    {
        // El mensaje empieza oculto.
        if (textoDobleSalto != null)
            textoDobleSalto.SetActive(false);

        // Si ya estaba guardado, el spray no reaparece.
        if (CheckpointRespawn.DobleSaltoGuardado())
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerMovement movimiento =
            other.GetComponent<PlayerMovement>();

        if (movimiento == null)
            return;

        // Desbloquear el doble salto.
        movimiento.DesbloquearDobleSalto();

        // Mostrar el mensaje.
        if (textoDobleSalto != null)
        {
            textoDobleSalto.SetActive(true);
            StartCoroutine(OcultarMensaje());
        }

        // Ocultar el spray sin detener la corrutina.
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
            sprite.enabled = false;

        // Si no hay texto asignado, desactivar directamente.
        if (textoDobleSalto == null)
            gameObject.SetActive(false);

        Debug.Log("¡Doble salto desbloqueado!");
    }

    private IEnumerator OcultarMensaje()
    {
        yield return new WaitForSeconds(duracionMensaje);

        if (textoDobleSalto != null)
            textoDobleSalto.SetActive(false);

        gameObject.SetActive(false);
    }
}