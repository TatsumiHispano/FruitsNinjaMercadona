using UnityEngine;

public class PointerFollow : MonoBehaviour
{
    
    public Camera cam;
    // Referencia pública a la cámara principal o a la cámara que se está utilizando para la conversión.
    

    // Update is called once per frame
    void Update()
    {
        // Convierte la posición actual del ratón en la pantalla (píxeles) a coordenadas del mundo del juego.
        // El eje Z predeterminado es el plano de la cámara, por lo que puede ser un valor no deseado.
        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        // 
    
        //  Crea un nuevo Vector3 usando solo las coordenadas X e Y convertidas.
        // Esto se hace para ignorar la coordenada Z (profundidad) que devuelve ScreenToWorldPoint,
        // asegurando que el objeto permanezca en el plano 2D o en una profundidad específica (Z=0 por defecto aquí).
        mousePos = new Vector3(mousePos.x, mousePos.y);
    
        //  Asigna la nueva posición (X, Y del ratón en el mundo) a la posición del objeto actual.
        // Esto hace que el objeto siga el movimiento del puntero del ratón en la escena.
        this.transform.position = mousePos;
    }
}
