using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Puntuacion : MonoBehaviour
{
    public static Puntuacion instance;

    [Header("UI")]
    public TextMeshProUGUI tiempoTexto;
    public TextMeshProUGUI plataformasTexto;

    private float tiempoSobrevivido = 0f;
    private int plataformasPisadas = 0;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        // Aumentar tiempo sobrevivido
        tiempoSobrevivido += Time.deltaTime;

        // Actualizar UI
        tiempoTexto.text = "Tiempo: " + tiempoSobrevivido.ToString("F1") + "s";
        plataformasTexto.text = "Plataformas: " + plataformasPisadas;
    }
    public void PlataformaNuevaPisada()
    {
        plataformasPisadas++;
        if (plataformasPisadas >= 30)
        {
            SceneManager.LoadScene("WinnerScene");
        }
    }
}
