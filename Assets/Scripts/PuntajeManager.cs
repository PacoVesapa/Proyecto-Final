using StarterAssets;
using TMPro;
using UnityEngine;

public class PuntajeManager : MonoBehaviour
{
    [Header("Puntaje")]
    public int puntajeActual = 0;
    private int recordPuntaje = 0;

    
    public TMP_Text TextoPuntaje;
    [Header("Interfaz de Derrota")]
    public TMP_Text TextoPuntajeFinal;
    public TMP_Text TextoRecord;
    public GameObject PanelGameOver;
    [Header("Interfaz de Victoria")]
    public TMP_Text TextoPuntajeFinalVictoria;
    public TMP_Text TextoRecordVictoria;
    public GameObject PanelVictoria;
    public static bool gameOver = false;
    void Start()
    {
        puntajeActual = 0;
        recordPuntaje = PlayerPrefs.GetInt("RecordPuntaje", 0);
        PanelGameOver.SetActive(false);
        ActualizarTextoPuntaje();
        
    }
    public void SumarPuntos(int cantidad)
    {
        if (gameOver)
        {
            return;
        }

        puntajeActual += cantidad;
        ActualizarTextoPuntaje();
    }
    public void ActualizarTextoPuntaje()
    {
        TextoPuntaje.text = "Puntaje: " + puntajeActual.ToString();
    }
    public void FinalizarPartidaMuerte()
    {
        gameOver = true;
        PanelGameOver.SetActive(true);
        TextoPuntajeFinal.text = "Puntaje Final: " + puntajeActual.ToString();
        if (puntajeActual > recordPuntaje)
        {
            recordPuntaje = puntajeActual;
            PlayerPrefs.SetInt("RecordPuntaje", recordPuntaje);
            PlayerPrefs.Save();
        }
        TextoRecord.text = "Record: " + recordPuntaje.ToString();
    }
    public void Victoria()
    {
        gameOver = true;
        PanelVictoria.SetActive(true);
        TextoPuntajeFinalVictoria.text = "Puntaje Final: " + puntajeActual.ToString();
        if (puntajeActual > recordPuntaje)
        {
            recordPuntaje = puntajeActual;
            PlayerPrefs.SetInt("RecordPuntaje", recordPuntaje);
            PlayerPrefs.Save();
        }
        TextoRecordVictoria.text = "Record: " + recordPuntaje.ToString();
    }
}
