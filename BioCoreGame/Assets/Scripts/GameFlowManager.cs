using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance;

    public int metaBacterias = 10;
    private int bacteriasEliminadas = 0;

    [Header("UI Elementos")]
    public Text contadorText;
    public GameObject panelVictoriaStoryboard;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        ActualizarUI();
        if (panelVictoriaStoryboard != null) panelVictoriaStoryboard.SetActive(false);
    }

    public void SumarBaja()
    {
        bacteriasEliminadas++;
        ActualizarUI();

        if (bacteriasEliminadas >= metaBacterias)
        {
            ActivarVictoria();
        }
    }

    void ActualizarUI()
    {
        if (contadorText != null)
            contadorText.text = "Patógenos Neutralizados: " + bacteriasEliminadas + " / " + metaBacterias;
    }

    void ActivarVictoria()
    {
        Time.timeScale = 0f;
        if (panelVictoriaStoryboard != null) panelVictoriaStoryboard.SetActive(true);
    }

    public void RegresarAlHub()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu_HealthHub");
    }
}
