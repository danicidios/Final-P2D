using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private int vida = 3;
    public float fuerzaRetroceso = 5f;
    public float duracionRetroceso = 0.2f;

    private Rigidbody2D rb;
    private bool retrocediendo = false;

    private SpriteRenderer spriteRenderer;
    private Color colorOriginal;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        colorOriginal = spriteRenderer.color;
    }

    public void PerderVida(Vector2 direccionDisparo)
    {
        vida--;

        StopAllCoroutines();

        StartCoroutine(Retroceso(direccionDisparo));

        if (vida == 2)
        {
            spriteRenderer.color = Color.magenta;
        }
        else if (vida == 1)
        {
            spriteRenderer.color = Color.red;
        }
        else if (vida <= 0)
        {
            Destroy(gameObject);
            return;
        }

        StartCoroutine(RestaurarColor());
    }

    IEnumerator Retroceso(Vector2 direccion)
    {
        retrocediendo = true;

        rb.linearVelocity = Vector2.zero;

        direccion = direccion.normalized;

        float tiempo = 0f;

        while (tiempo < duracionRetroceso)
        {
            rb.MovePosition(
                rb.position + direccion * fuerzaRetroceso * Time.fixedDeltaTime
            );

            tiempo += Time.fixedDeltaTime;

            yield return new WaitForFixedUpdate();
        }

        rb.linearVelocity = Vector2.zero;

        retrocediendo = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Player jugador = collision.gameObject.GetComponent<Player>();

        if (jugador != null)
        {
            jugador.MenosSaludJugador();
        }
    }
    public bool EstaRetrocediendo()
    {
        return retrocediendo;
    }
    IEnumerator RestaurarColor()
    {
        yield return new WaitForSeconds(0.2f);

        spriteRenderer.color = colorOriginal;
    }

}