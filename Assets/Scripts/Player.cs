using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{
    public float velocidad = 5f;

    public float distanciaAtaque = 1.5f;

    public GameObject proyectil;
    public float velocidadProyectil = 20f;

   
    public int vidas = 3;

    private Vector2 ultimaDireccion = Vector2.right;
    private bool invulnerable = false;

    private SpriteRenderer spriteRenderer;
    private Color colorOriginal;
    public LayerMask capaDestruible;

    private Animator animator;
    private int itemCounter = 0;
    public TMP_Text counterText;
    public Transform sprite;
    private Rigidbody2D rb;

    public Image imagenCorazon;
    public Sprite[] spritesCorazon;
    public GameObject panelReiniciar;

    public float intervaloPasos = 0.4f;
    private float temporizadorPasos = 0f;
    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        colorOriginal = spriteRenderer.color;

        ActualizarCorazon();

        panelReiniciar.SetActive(false);
    }

    void Update()
    {
        Mover();
        DestruirFrente();
        Disparar();
    }
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    void Mover()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector2 direccion = new Vector2(x, y).normalized;

        animator.SetBool("isWalking", direccion != Vector2.zero);

        if (direccion != Vector2.zero)
        {
            ultimaDireccion = direccion;

            if (direccion.x > 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
                spriteRenderer.flipX = false;
            }
            else if (direccion.x < 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
                spriteRenderer.flipX = true;
            }
            else if (direccion.y > 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 90);
                spriteRenderer.flipX = false;
            }
            else if (direccion.y < 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, -90);
                spriteRenderer.flipX = false;
            }

            temporizadorPasos -= Time.deltaTime;

            if (temporizadorPasos <= 0)
            {
                SoundManager.Play("PlayerWalk");
                temporizadorPasos = intervaloPasos;
            }
        }
        else
        {
            temporizadorPasos = 0f;
        }
    }


    void DestruirFrente()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                ultimaDireccion,
                distanciaAtaque,
                capaDestruible
            );
            SoundManager.Play("Dig");

            if (hit.collider != null)
            {
                Tilemap tilemap = hit.collider.GetComponent<Tilemap>();

                if (tilemap != null)
                {
                    Vector3Int celda = tilemap.WorldToCell(
                        hit.point + (Vector2)ultimaDireccion.normalized * 0.05f
                    );

                    if (tilemap.HasTile(celda))
                    {
                        tilemap.SetTile(celda, null);
                        Debug.Log("¡Tile destruido!");
                    }
                }
            }
            else
            {
                Debug.Log("No se encontró ningún tile");
            }
        }
    }

    void Disparar()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject objeto = Instantiate(
                proyectil,
                transform.position,
                Quaternion.identity
            );
            SoundManager.Play("Shoot");

            Proyectil script = objeto.GetComponent<Proyectil>();

            if (script != null)
            {
                script.Disparar(ultimaDireccion);
            }
        }
    }



    public void MenosSaludJugador()
    {
        if (invulnerable)
            return;

        vidas--;

        SoundManager.Play("PlayerDamage");

        ActualizarCorazon();
        if (vidas <= 0)
        {
            panelReiniciar.SetActive(true);
            Destroy(gameObject);
            return;
        }

        StartCoroutine(ParpadearDanio());
    }




    IEnumerator ParpadearDanio()
    {
        invulnerable = true;

        // Ponerse rojo una sola vez
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.15f);

        // Recuperar el color original
        spriteRenderer.color = colorOriginal;

        invulnerable = false;
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item") && collision.gameObject.activeSelf)
        {
            collision.gameObject.SetActive(false);
            SoundManager.Play("Item");

            itemCounter++;

            counterText.text = "Basura: " + itemCounter + "/18";

            if (itemCounter >= 18)
            {
                PasarSiguienteNivel();
            }
        }
    }
    void PasarSiguienteNivel()
    {

        SceneManager.LoadScene(2);
    }
    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector2 direccion = new Vector2(x, y).normalized;

        rb.MovePosition(
            rb.position + direccion * velocidad * Time.fixedDeltaTime
        );
    }

    void ActualizarCorazon()
    {
        if (imagenCorazon == null)
        {
            Debug.LogError("No has asignado Imagen Corazon en el Inspector");
            return;
        }

        if (spritesCorazon == null || spritesCorazon.Length != 4)
        {
            Debug.LogError("Debes asignar exactamente 4 sprites al arreglo Sprites Corazon");
            return;
        }

        imagenCorazon.sprite = spritesCorazon[vidas];

        Debug.Log("Corazón actualizado. Vidas: " + vidas);
    }

    public void ReiniciarNivel()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

}
