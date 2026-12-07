using UnityEngine;

public class VidaEnemigo : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Player jugador = other.GetComponent<Player>();

        if (jugador != null)
        {
            jugador.MenosSaludJugador();
        }
    }
}
