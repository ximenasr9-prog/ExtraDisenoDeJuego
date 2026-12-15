using UnityEngine;

public class Lava : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Toco algo");
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("toco al jugador");
            VidaJugador.instance.PerderVida();

        }
    }
}
