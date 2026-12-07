
using System.Collections;
using UnityEngine;

public class ProxDetector : MonoBehaviour
{
    private GameObject player;
    private Rigidbody2D rb;
    private Enemy enemy;
    private Animator animator;

    [Header("Movimiento")]
    [SerializeField] private float speed = 1.5f;

    [Header("Deteccion")]
    [SerializeField] private LayerMask capasVision;

    private bool hasLineOfSight = false;
    private bool detectando = false;
    private bool deteccionTerminada = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rb = GetComponent<Rigidbody2D>();
        enemy = GetComponent<Enemy>();
        animator = GetComponent<Animator>();

        if (rb == null)
            Debug.LogError("Falta Rigidbody2D en el enemigo");

        if (enemy == null)
            Debug.LogError("Falta Enemy en el mismo objeto");

        if (animator == null)
            Debug.LogError("Falta Animator en el mismo objeto");
    }

    private void FixedUpdate()
    {
        if (enemy.EstaRetrocediendo())
        {
            animator.SetBool("Walking", false);
            return;
        }

        if (player == null)
            return;

        Vector2 direccion =
            (Vector2)player.transform.position - rb.position;

        float distancia = direccion.magnitude;

        RaycastHit2D[] hits = Physics2D.RaycastAll(
            rb.position,
            direccion.normalized,
            distancia,
            capasVision
        );

        hasLineOfSight = false;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.CompareTag("Player"))
            {
                hasLineOfSight = true;
                break;
            }
            else if (hit.collider.gameObject.layer ==
                     LayerMask.NameToLayer("Paredes"))
            {
                hasLineOfSight = false;
                break;
            }
        }

        // Si detecta al jugador por primera vez
        if (hasLineOfSight && !detectando && !deteccionTerminada)
        {
            StartCoroutine(AnimacionDeteccion());
        }

        // No moverse mientras reproduce la animación
        if (detectando || !deteccionTerminada)
        {
            animator.SetBool("Walking", false);
            return;
        }

        if (hasLineOfSight)
        {
            animator.SetBool("Walking", true);

            Vector2 destino = Vector2.MoveTowards(
                rb.position,
                player.transform.position,
                speed * Time.fixedDeltaTime
            );

            rb.MovePosition(destino);
        }
        else
        {
            animator.SetBool("Walking", false);

            Debug.DrawRay(rb.position, direccion, Color.red);
        }
    }


    IEnumerator AnimacionDeteccion()
    {
        SoundManager.Play("EnemyAwake");
        detectando = true;

        animator.SetBool("Detectado", true);
        animator.SetBool("Walking", false);

        Debug.Log("Comenzó la detección");

        float espera = 0f;

        // Esperar a que comience AwakeEnemy
        while (!animator.GetCurrentAnimatorStateInfo(0).IsName("AwakeEnemy"))
        {
            espera += Time.deltaTime;

            if (espera > 3f)
            {
                Debug.LogError("No se encontró el estado AwakeEnemy");
                detectando = false;
                yield break;
            }

            yield return null;
        }

        Debug.Log("Entró al estado AwakeEnemy");

        // Esperar a que termine la animación
        while (animator.GetCurrentAnimatorStateInfo(0).IsName("AwakeEnemy") &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        detectando = false;
        deteccionTerminada = true;

        Debug.Log("¡Detección terminada! Comienza la persecución.");
    }

}
