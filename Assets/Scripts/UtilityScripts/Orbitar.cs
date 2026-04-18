using UnityEngine;

public class Orbitar : MonoBehaviour
{
    [Header("Configuración de Órbita")]
    [SerializeField] private Transform objetivo; // El objeto central
    [SerializeField] private float velocidad = 20f;
    [SerializeField] private Vector3 eje = Vector3.up; // Eje de rotación (Y por defecto)

    void Update()
    {
        if (objetivo != null)
        {
            // 1. Punto central (objetivo.position)
            // 2. Eje sobre el que gira (eje)
            // 3. Ángulos a girar (velocidad * Time.deltaTime)
            transform.RotateAround(objetivo.position, eje, velocidad * Time.deltaTime);
        }
    }
}