using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text textoPuntos;
    private int puntos;
    private int totalCubos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puntos = 0;
        textoPuntos.text = puntos.ToString();
        totalCubos = transform.childCount;
    }

    // Update is called once per frame
    void Update()
    {
        if (puntos >= totalCubos)
        {
            Debug.Log("¡Has ganado!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            //SceneManager.LoadScene("Nivel2");
        }
    }
    public void SumarPuntos()
    {
        puntos++;
        textoPuntos.text = puntos.ToString();
        
    }
}
