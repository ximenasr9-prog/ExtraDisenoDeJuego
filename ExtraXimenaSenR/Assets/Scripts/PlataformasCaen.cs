using UnityEngine;

public class PlataformasCaen : MonoBehaviour
{
    public float tiempoParaCaer = 3f;
    public float tiempoParaReaparecer = 10f;

    public float minX = -7f;
    public float maxX = 7f;
    public float minY = -2f;
    public float maxY = 3f;

    private Rigidbody2D rb;
    private bool cayendo = false;
    private bool yaPisada = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Si el jugador pisa la plataforma
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!yaPisada)
            {
                yaPisada = true;
                Puntuacion.instance.PlataformaNuevaPisada();
            }

            if (!cayendo)
            {
                cayendo = true;
                Invoke("Soltar", tiempoParaCaer);
            }
        }

        // Si toca la lava
        if (collision.gameObject.CompareTag("Lava"))
        {
            Desaparecer();
        }
    }

    void Soltar()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        Invoke("Reaparecer", tiempoParaReaparecer);
    }

    void Desaparecer()
    {
        gameObject.SetActive(false);
        Invoke("Reaparecer", tiempoParaReaparecer);
    }

    void Reaparecer()
    {
        // Nueva posición aleatoria
        float nuevaX = Random.Range(minX, maxX);
        float nuevaY = Random.Range(minY, maxY);

        transform.position = new Vector3(nuevaX, nuevaY, transform.position.z);

        // Reset rotación
        transform.rotation = Quaternion.identity;

        // Reset física
        rb.bodyType = RigidbodyType2D.Static;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        // Reset contactos previos
        rb.simulated = false;
        rb.simulated = true;

        // Reactivar plataforma
        gameObject.SetActive(true);

        // Reset estados
        cayendo = false;
        yaPisada = false;
    }
}
