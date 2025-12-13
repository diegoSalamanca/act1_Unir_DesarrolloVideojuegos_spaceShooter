//Código desarrollado por: Diego Salamanca para la asignatura Desarrollo de videojuegos
//Master universitario en Diseño  y Desarrollo de Videojuegos
//Universidad Internacional de la Rioja España 

using System.Collections;
using UnityEngine;

public class Oleadas : MonoBehaviour
{
    [SerializeField] GameObject prefabEnemigo;
    [SerializeField] Transform puntoSpawnSuperior;
    [SerializeField] Transform puntoSpawnInferior;
    [SerializeField] Score score;
    [SerializeField] float tiempoEntreEnemigosDefault;
    [SerializeField] float velocidadEnemigosDefault;
    [SerializeField] float tiempoEntreEnemigos;
    [SerializeField] float velocidadEnemigos;
    [SerializeField] float velocidadMaximaEnemigos;
    [SerializeField] float tiempoMinimoEntreEnemigos;
    [SerializeField] float IncrementoDificultad;

   

    void OnEnable()
    {
        StartCoroutine(LineSpawning());
        tiempoEntreEnemigos = tiempoEntreEnemigosDefault;
        velocidadEnemigos = velocidadEnemigosDefault;
        score.ResetScore();
    }

    void OnDisable()
    { 
        StopAllCoroutines();
    }


    IEnumerator LineSpawning()
    {
        Vector3 posTop = puntoSpawnSuperior.position;
        Vector3 posBottom = puntoSpawnInferior.position;       

        while (gameObject.activeInHierarchy)
        {
            if(tiempoEntreEnemigos< tiempoMinimoEntreEnemigos)            
                tiempoEntreEnemigos = tiempoMinimoEntreEnemigos;
            
            if(velocidadEnemigos > velocidadMaximaEnemigos)
                velocidadEnemigos = velocidadMaximaEnemigos;


            float t = Random.Range(0f, 1f);
            Vector3 startPosition = Vector3.Lerp(posTop, posBottom, t);
            var enemy = Instantiate(prefabEnemigo, startPosition, Quaternion.identity);
            enemy.GetComponent<Enemigos>().speed = velocidadEnemigos;
            yield return new WaitForSeconds(tiempoEntreEnemigos);

        }   
        
    }

    public void AumentarDificultad()
    {
        tiempoEntreEnemigos -= IncrementoDificultad;
        velocidadEnemigos += IncrementoDificultad;
    }


}
