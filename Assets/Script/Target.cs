using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Target : MonoBehaviour
{
    // Declaración de una variable privada para almacenar la referencia al Rigidbody del objeto.
    private Rigidbody _rigidbody;
    // Variables para definir el rango de fuerza vertical inicial.
    private float minForce = 12,
    // La fuerza máxima que se aplicará verticalmente.
                  maxForce = 14,
    // El torque máximo (rotación) que se aplicará en cualquier eje.
                  maxTorque = 10,
    // El rango horizontal (X) dentro del cual el objeto puede aparecer.
                  xRange = 4,
    // La posición vertical (Y) desde donde aparecerá el objeto.
                  ySpawnPos = -6;
    // Referencia al script GameManager.
    private GameManager gameManager;
    // Valor de puntos que otorga este objeto al ser destruido/seleccionado.
    public int pointValue;
    // Sistema de partículas para la explosión al destruir el objeto.
    public ParticleSystem explosion;
    
    // Start se llama una vez al comienzo, antes de la primera actualización del frame.
    void Start()
    {
        // Obtiene el componente Rigidbody adjunto a este GameObject.
        _rigidbody = this.GetComponent<Rigidbody>();
        // Aplica una fuerza inicial en la dirección 'arriba' usando un modo de impulso.
        _rigidbody.AddForce(RandomForce(), ForceMode.Impulse);
        // Aplica un torque (rotación) aleatorio en los tres ejes (X, Y, Z) con modo de impulso.
        _rigidbody.AddTorque(RandomTorque(),
                              RandomTorque(),
                              RandomTorque() , ForceMode.Impulse
                             );
        // Encuentra el GameObject llamado "GameManager" y obtiene su componente GameManager.
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Método privado para calcular y devolver un Vector3 de fuerza aleatoria hacia arriba.
    private Vector3 RandomForce()
    {
        // Devuelve un vector que apunta hacia arriba, escalado por un valor aleatorio entre minForce y maxForce.
        return Vector3.up * Random.Range(minForce, maxForce);
    }

    // Método privado para calcular y devolver un valor de torque aleatorio.
    private float RandomTorque()
    {
        // Devuelve un valor float aleatorio entre -maxTorque y maxTorque.
        return Random.Range(-maxTorque, maxTorque);
    }

    // Método privado para calcular y devolver una posición de aparición aleatoria.
    private Vector3 RandomSpawnPos()
    {
        // Devuelve un Vector3 con una X aleatoria dentro del xRange y la posición Y fija de spawn.
        return new Vector3(Random.Range(-xRange, xRange), ySpawnPos);
    }

    // Se llama cada frame mientras el puntero del ratón está sobre el collider del objeto.
    private void OnMouseOver()
    {
        // Comprueba si el estado actual del juego es "inGame".
        if (gameManager.gameState == GameManager.GameState.inGame)
        {
            // Destruye este GameObject.
            Destroy(gameObject);
            // Llama al método UpdateScore en el GameManager, sumando el valor de puntos.
            gameManager.UpdateScore(pointValue);
            // Instancia el sistema de partículas de explosión en la posición y rotación del objeto.
            Instantiate(explosion, transform.position, explosion.transform.rotation);
        
            
        }
        
    }

    // Se llama cuando el collider de este objeto toca otro collider (marcado como trigger).
    private void OnTriggerEnter(Collider other)
    {
        // Comprueba si el otro objeto tiene la etiqueta "killzone".
        if (other.gameObject.CompareTag("killzone"))
        {
            // La línea para restar puntos está comentada.
            //gameManager.UpdateScore(-pointValue);
            // Comprueba si este objeto tiene la etiqueta "Good".
            if (this.CompareTag("Good"))
            {
                // Si es un objeto "Good" y entra en la killzone, llama a GameOver.
                gameManager.GameOver();
                // Destruye este GameObject.
                Destroy(gameObject);

            }
           
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
