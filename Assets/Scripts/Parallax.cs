//Código desarrollado por: Diego Salamanca para la asignatura Desarrollo de videojuegos
//Master universitario en Diseño  y Desarrollo de Videojuegos
//Universidad Internacional de la Rioja España 

using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private float velocidad;
    [SerializeField] private Vector3 direccion;
    [SerializeField] private float anchoImagen;
    private Vector3 posicionInicial;
    
    void Start()
    {
        posicionInicial = transform.position;
    }

    // Update is called once per frame
    void Update()
    {           
        float espacio = velocidad * Time.time;
        float resto = espacio % anchoImagen;

        
        transform.position = posicionInicial + resto * direccion;
    }
}
