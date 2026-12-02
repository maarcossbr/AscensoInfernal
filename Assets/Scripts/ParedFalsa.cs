using UnityEngine;

public class ParedFalsa : MonoBehaviour
{
    [SerializeField] private SpriteRenderer paredVisual;
    [SerializeField] private float transparencia = 0.2f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CambiarTransparencia(transparencia);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CambiarTransparencia(1f);
        }
    }

    private void CambiarTransparencia(float alpha)
    {
        if (paredVisual == null)
            return;

        Color color = paredVisual.color;
        color.a = alpha;
        paredVisual.color = color;
    }
}
