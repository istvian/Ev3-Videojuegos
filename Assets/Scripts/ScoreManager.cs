using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreUIText, countUIText, timeUIText, puntajeFinalText, tiempoFinalText;
    public static ScoreManager instance;
    [SerializeField] GameObject[] coleccionables;
    [SerializeField] GameObject[] todosLosColeccionables;
    [SerializeField] GameObject door, gameoverScreen, victoriaScreen;
    [SerializeField] int count = 0, todoCount = 0;
    [SerializeField] float timeLeft = 60;
    [SerializeField] bool gameIsRunning = true;

    public int puntaje = 0;
    string mensaje = "Puntaje: ";

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        coleccionables = GameObject.FindGameObjectsWithTag("Coleccionable");
        var itemEspeciales = GameObject.FindGameObjectsWithTag("ItemEspecial");
        todosLosColeccionables = coleccionables.Concat(itemEspeciales).ToArray();
        scoreUIText.text = mensaje + puntaje;
        countUIText.text = count + "/" + coleccionables.Length;
    }
    void Update()
    {
        if (!gameIsRunning) return;
        timeLeft -= Time.deltaTime;
        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        string formattedTime = string.Format("{0:00}:{1:00}", minutes, seconds);
        timeUIText.text = formattedTime;
        if (timeLeft <= 0)
        {
            timeLeft = 0;
            GameOverScreen();
        }
    }
    public void ColeccionableNormal()
    {
        puntaje++;
        count++;
        todoCount++;
        scoreUIText.text = mensaje + puntaje;
        countUIText.text = count + "/" + coleccionables.Length;
        if (count == coleccionables.Length)
        {
            UnlockDoor();
        }
        if (todoCount >= todosLosColeccionables.Length)
        {
            VictoriaScreen();
        }
        Debug.Log("Puntaje:" + puntaje);
    }
    public void UnlockDoor()
    {
        door.SetActive(false);
    }
    public void ColeccionableEspecial()
    {
        todoCount++;
        puntaje += 3;
        scoreUIText.text = mensaje + puntaje;
        Debug.Log("Puntaje:" + puntaje);
        if (todoCount >= todosLosColeccionables.Length)
        {
            VictoriaScreen();
        }
    }
    public void ColeccionableTrampa()
    {
        puntaje--;
        scoreUIText.text = mensaje + puntaje;
        Debug.Log("Puntaje:" + puntaje);
    }
    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void GameOverScreen()
    {
        gameIsRunning = false;
        gameoverScreen.SetActive(true);
        PlayerController.instance.isAlive = false;
    }
    public void VictoriaScreen()
    {
        gameIsRunning = false;
        victoriaScreen.SetActive(true);
        puntajeFinalText.text = "Puntaje final: " + puntaje;
        tiempoFinalText.text = "Tiempo restante: " + timeLeft;
        PlayerController.instance.isAlive = false;
    }
    public void AddTime()
    {
        timeLeft += 15;
    }
}
