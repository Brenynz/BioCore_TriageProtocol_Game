using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Paneles de Navegación")]
    public GameObject panelIntro;
    public GameObject panelHealthHub;

    void Start()
    {
        // Al iniciar, muestra el Storyboard de Intro y oculta el Hub
        if (panelIntro != null) panelIntro.SetActive(true);
        if (panelHealthHub != null) panelHealthHub.SetActive(false);
    }

    public void IrAlHub()
    {
        panelIntro.SetActive(false);
        panelHealthHub.SetActive(true);
    }

    public void IniciarJuego()
    {
        // Carga la escena del juego
        SceneManager.LoadScene("Gameplay_Level");
    }

    public void LlamarEmergencias()
    {
        // Ejecuta el marcador telefónico en dispositivos móviles
        Application.OpenURL("tel:911");
    }

    public void LlamarCruzRoja()
    {
        Application.OpenURL("tel:5556581111");
    }
}
