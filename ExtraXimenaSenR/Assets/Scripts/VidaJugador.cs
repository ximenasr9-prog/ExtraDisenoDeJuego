using UnityEngine;
using UnityEngine.SceneManagement;

public class VidaJugador : MonoBehaviour
{
    public static VidaJugador instance;

    public int vidas = 3;
    private Vector3 posicionInicial;

    void Awake()
    {
        instance = this;
    }
   
    void Start()
    {
        posicionInicial = transform.position;

    }

    public void PerderVida()
    {
        vidas--;
        Debug.Log("Perdí una vida");

        if (vidas <= 0)
        {
            // Cargar escena de Game Over
            SceneManager.LoadScene("EGameOver");

        }
        else
        {
            // Regresar al jugador a su posición inicial
            transform.position = posicionInicial;
            Debug.Log(posicionInicial);
        }
    }

}
