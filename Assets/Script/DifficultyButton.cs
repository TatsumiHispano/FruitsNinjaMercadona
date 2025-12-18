using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{
    private Button botonIniciar;
// Referencia privada al componente Button adjunto a este GameObject.
    private GameManager gameManager;
// Referencia al script GameManager que gestiona la lógica principal del juego.
    [Range(1,3)]
// Atributo que restringe el valor de la variable 'difficulty_' en el Inspector de Unity a un rango entre 1 y 3 (usado para niveles de dificultad).
    public int difficulty_;
// Nivel de dificultad que este botón activará (1=Fácil, 2=Medio, 3=Difícil, según el GameManager).

// Start se llama una vez al comienzo, antes de la primera actualización del frame.
    void Start()
    {
        // Obtiene el componente Button adjunto a este GameObject.
        botonIniciar = GetComponent<Button>();
        // Busca el GameObject llamado "GameManager" en la escena y obtiene su componente GameManager.
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        // Añade el método 'SetDifficulty' como oyente al evento 'onClick' del botón.
        // Esto significa que la función SetDifficulty se ejecutará cuando se haga clic en el botón. 
        botonIniciar.onClick.AddListener(SetDifficulty);
    }


// El método Update está aquí, pero no contiene código, por lo que no hace nada en cada frame.


// Método privado que se ejecuta al pulsar el botón.
    private void SetDifficulty()
    {
        // Llama al método StartGame del GameManager, pasándole el valor de dificultad definido en este botón.
        gameManager.StartGame(difficulty_);
    }
    void Update()
    {
        
    }
}
