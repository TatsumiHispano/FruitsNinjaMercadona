using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    

    public List<GameObject> targets;
// Lista de prefabs de GameObjects que serán instanciados (los objetivos que el jugador debe seleccionar/destruir).
    public List<GameObject> lives;

// Lista de GameObjects que representan visualmente las vidas (ej. iconos de corazón en la UI).
    public float spawnRate = 1.0f;

// Frecuencia inicial de aparición de objetivos (tiempo en segundos entre spawns).
    private int numberOfLifes = 3;

// Contador privado de las vidas restantes del jugador.
    private int score = 0;
// Puntuación actual del jugador.
    public GameObject LivesPanel;
    
// Referencia al panel de la UI que contiene los iconos de las vidas.
    public TextMeshProUGUI GameOverText;

// Referencia al componente TextMeshPro para mostrar el mensaje de "Game Over".
    public TextMeshProUGUI ScoreText;

// Referencia al componente TextMeshPro para mostrar la puntuación actual/máxima.
    public Button RestartButton;

// Referencia al botón que permite reiniciar el juego.
    public GameObject menuInicio;

// Referencia al panel o menú que aparece al inicio del juego.
    private int maxScore;

// Almacena la puntuación máxima cargada o calculada.
    private const string MAX_SCORE = "MAX_SCORE";

// Constante que define la clave utilizada para guardar la puntuación máxima en PlayerPrefs.
    public ParticleSystem confettiPrefab;
// Prefab del sistema de partículas de confeti, usado al superar la puntuación máxima.

// Enumeración para definir los posibles estados del juego (máquina de estados). 
    public enum GameState
    {
        loading, // Estado inicial o de carga de recursos.
        inGame, // Estado principal de juego activo.
        pause, // Estado de pausa, el tiempo se detiene.
        gameOver, // Estado final después de perder todas las vidas.

    }

    public GameState gameState;
// Variable pública para almacenar el estado actual del juego.

// Start se llama una vez al comienzo.
    void Start()
    {
        // Muestra la puntuación máxima guardada en la UI al inicio.
        ShowMaxScore();
        // Asegura que el tiempo del juego esté corriendo a velocidad normal.
        Time.timeScale = 1f;
    }

// Update se llama una vez por frame.
    void Update()
    {
        // Detecta la pulsación de la tecla 'P'.
        if (Input.GetKeyDown(KeyCode.P))
        {
            // Alterna entre el estado de pausa y juego.
            TogglePause();
        }
    }

// Método para pausar o reanudar el juego.
    void TogglePause()
    {
        // Si el juego está activo, lo pausa.
        if (gameState == GameState.inGame)
        {
            gameState = GameState.pause;
            Time.timeScale = 0; // Detiene el tiempo del juego.
            Debug.Log("Pause");
            // Si el juego está en pausa, lo reanuda.
        }
        else if (gameState == GameState.pause)
        {
            gameState = GameState.inGame;
            Time.timeScale = 1; // Reanuda el tiempo del juego.
            Debug.Log("En marcha");
        }
    }

// Método público para iniciar el juego, llamado desde el menú o botones de dificultad.
    public void StartGame(int difficulty_)
    {
        // Ajustar dificultad de spawn (si la dificultad es 1, spawnRate se mantiene; si es 3, se divide por 3).
        spawnRate = spawnRate / difficulty_;

        // Asignar vidas según la dificultad seleccionada.
        if (difficulty_ == 1) numberOfLifes = 3; // fácil (3 vidas)
        else if (difficulty_ == 2) numberOfLifes = 2; // medio (2 vidas)
        else if (difficulty_ == 3) numberOfLifes = 1; // difícil (1 vida)

        // Activar los iconos de vidas necesarios y restaurar su opacidad visual.
        for (int i = 0; i < lives.Count; i++)
        {
            // Activa solo los GameObjects de vida necesarios.
            lives[i].SetActive(i < numberOfLifes);

            // Restaura la opacidad del icono de corazón a 1f (completamente visible).
            Image heart = lives[i].GetComponent<Image>();
            var c = heart.color;
            c.a = 1f;
            heart.color = c;
        }

        // Establece el estado a "en juego".
        gameState = GameState.inGame;
        // Inicia la corrutina para generar objetivos.
        StartCoroutine(SpawTarget());
        // Resetea y muestra la puntuación (puntuación inicial 0).
        UpdateScore(0);
        // Oculta los elementos de fin de juego y menú.
        GameOverText.gameObject.SetActive(false);
        RestartButton.gameObject.SetActive(false);
        menuInicio.gameObject.SetActive(false);
        // Muestra el panel de vidas.
        LivesPanel.gameObject.SetActive(true);
    }

// Corrutina (función que puede pausarse y reanudarse) para generar objetivos.
    IEnumerator SpawTarget()
    {
        // El bucle se mantiene mientras el estado sea "inGame".
        while (gameState == GameState.inGame)
        {
            // Espera la cantidad de segundos definida por spawnRate.
            yield return new WaitForSeconds(spawnRate);
            // Selecciona un índice aleatorio de la lista de prefabs de objetivos.
            int index = Random.Range(0, targets.Count);
            // Crea una instancia del objetivo seleccionado en la escena.
            Instantiate(targets[index]);
        }
    }

// Método público para actualizar y mostrar la puntuación.
    public void UpdateScore(int scoreToAdd)
    {
        // Suma el valor proporcionado a la puntuación actual.
        score = score + scoreToAdd;
        // Actualiza el texto de la puntuación en la UI.
        ScoreText.text = "Score: " + score;
    }


// Método público llamado cuando el jugador pierde una vida (ej. un objetivo bueno llega a la killzone).
    public void GameOver()
    {
        // Reduce el contador de vidas.
        numberOfLifes--;
        // Si aún quedan vidas, cambia la transparencia del icono de vida correspondiente.
        if (numberOfLifes >= 0)
        {
            // Obtiene el componente Image de la vida perdida.
            Image heartImage = lives[numberOfLifes].GetComponent<Image>();
            // Baja la opacidad para indicar visualmente que la vida se ha perdido.
            var tempColor = heartImage.color;
            tempColor.a = 0.3f; // Opacidad reducida.
            heartImage.color = tempColor;
        }

        // Si no quedan vidas, el juego termina.
        if (numberOfLifes <= 0)
        {
            // Muestra los elementos de fin de juego.
            GameOverText.gameObject.SetActive(true);
            RestartButton.gameObject.SetActive(true);
            // Comprueba y guarda la puntuación máxima si se ha superado.
            SetMaxScore();
            // Cambia el estado del juego a "gameOver".
            gameState = GameState.gameOver;
        }



    }

// Método para reiniciar el juego cargando de nuevo la escena actual. (Requiere UnityEngine.SceneManagement)
    public void Restart()
    {
        // Carga la escena activa (reinicia el nivel).
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

// Carga y muestra la puntuación máxima guardada.
    public void ShowMaxScore()
    {
        // Carga la puntuación máxima de PlayerPrefs (o 0 si no existe).
        maxScore = PlayerPrefs.GetInt(MAX_SCORE, 0);
        // Muestra la puntuación máxima en el ScoreText.
        ScoreText.text = "Max Score: " + maxScore;
    }

// Guarda la puntuación actual como máxima si supera el récord anterior.
    public void SetMaxScore()
    {
        // Obtener el valor actual guardado (por si no se hizo ShowMaxScore antes)
        maxScore = PlayerPrefs.GetInt(MAX_SCORE, 0);
        // Comprueba si la puntuación actual es un nuevo récord.
        if (score > maxScore)
        {
            // Guardar nuevo max en PlayerPrefs.
            PlayerPrefs.SetInt(MAX_SCORE, score);
            // Guarda los cambios en el disco.
            PlayerPrefs.Save();

            // Actualizar variable local y UI.
            maxScore = score;
            ShowMaxScore();
            // Reproducir confetti (celebración de récord).
            if (confettiPrefab != null)
            {
                // Intentamos instanciar frente a la cámara
                Camera cam = Camera.main;
                Vector3 spawnPos;
                Quaternion spawnRot = Quaternion.identity;

                if (cam != null)
                {
                    // Calcula una posición 2 unidades delante de la cámara principal.
                    spawnPos = cam.transform.position + cam.transform.forward * 2f;
                    // Orienta el confeti hacia adelante.
                    spawnRot = Quaternion.LookRotation(cam.transform.forward);
                }
                else
                {
                    // Si no hay cámara principal, usa el origen como posición de fallback.
                    spawnPos = Vector3.zero;
                }

                // Instanciar el sistema de partículas en la posición y rotación calculadas.
                ParticleSystem ps = Instantiate(confettiPrefab, spawnPos, spawnRot);
                ps.Play();

                // Calcular tiempo seguro para destruir el sistema
                float destroyDelay = 8f; // valor por defecto
                try
                {
                    // Intenta obtener la duración total del sistema de partículas.
                    var main = ps.main;
                    // Intentamos calcular duración segura 
                    float d = main.duration;
                    float lifetime = 0f;
                    if (main.startLifetime.mode == ParticleSystemCurveMode.Constant)
                        lifetime = main.startLifetime.constant;
                    else
                        lifetime = 2f; // estimación si es curva
                    // Retardo total = Duración del sistema + Vida máxima de las partículas + margen.
                    destroyDelay = d + lifetime + 0.5f;
                }
                catch
                {
                    // En caso de error, usa el valor por defecto.
                    destroyDelay = 8f;


                }

                // Destruye el GameObject del sistema de partículas después del tiempo seguro.
                Destroy(ps.gameObject, destroyDelay);
            }
            else
            {
                // Muestra una advertencia si el prefab no está asignado.
                Debug.LogWarning("Confetti prefab no asignado en GameManager.");
            }

        }
    }
}
