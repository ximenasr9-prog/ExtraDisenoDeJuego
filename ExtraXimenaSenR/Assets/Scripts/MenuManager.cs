using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MenuManager : MonoBehaviour
{

    public GameObject PauseMenu;

    private bool paused = false;
    void Update()
    {
        if(PauseMenu != null && Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused) {
                Resume();
            }
            else
            {
                pausegame();
            }
        }
    }

    public void pausegame()
    {
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;
        paused = true;

    }
    public void Resume()
    {
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
        paused = false;
    }

    public void Jugar()
    { SceneManager.LoadScene("Nivel1");
    }
    public void GoMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("La Aplicacion se cerrara");

    }
    

}
