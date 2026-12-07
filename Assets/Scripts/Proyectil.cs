
using UnityEngine;

public class Proyectil : MonoBehaviour
{
    public float velocidad = 20f;
    public float tiempoVida = 5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    public void Disparar(Vector2 direccion)
    {
        rb.linearVelocity = direccion.normalized * velocidad;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignorar al jugador
        if (collision.CompareTag("Player") ||
            collision.GetComponentInParent<Player>() != null)
        {
            return;
        }

        // Buscar el componente Enemy
        Enemy enemigo = collision.GetComponentInParent<Enemy>();

        if (enemigo != null)
        {
            Vector2 direccion = (enemigo.transform.position - transform.position).normalized;
            enemigo.PerderVida(direccion);

            Destroy(gameObject);
            return;
        }

        // Destruir proyectil al tocar paredes
        if (collision.gameObject.layer ==
            LayerMask.NameToLayer("Paredes"))
        {
            Destroy(gameObject);
        }
    }
}
