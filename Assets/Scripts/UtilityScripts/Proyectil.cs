using UnityEngine;

public class Proyectil : MonoBehaviour
{
    // CONTADOR GLOBAL DE OBJETOS DESTRUIDOS
    public static int objetosDestruidos = 0;

    void OnCollisionEnter(Collision collision)
    {
        // Si el proyectil impacta un obstáculo
        if (collision.gameObject.CompareTag("ItemObstaculo"))
        {
            objetosDestruidos++;                     // Incrementa contador global
            Destroy(collision.gameObject);           // Destruye el obstáculo
        }

        // Siempre destruir el proyectil al impactar
        Destroy(gameObject);
    }
}

