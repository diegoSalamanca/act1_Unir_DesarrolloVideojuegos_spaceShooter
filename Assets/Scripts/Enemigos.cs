//Código desarrollado por: Diego Salamanca para la asignatura Desarrollo de videojuegos
//Master universitario en Diseño  y Desarrollo de Videojuegos
//Universidad Internacional de la Rioja España 

using UnityEngine;

public class Enemigos : MonoBehaviour
{
    public float speed = 1f;
    Vector3 linearVelocity = Vector3.left;

    [SerializeField] GameObject explosionSprite, enemigoSprite;

    [SerializeField] AudioSource sonidoExplosion;

    [SerializeField] Collider2D collider;

    void Update()
    {
        transform.Translate(linearVelocity * speed * Time.deltaTime);
        if (transform.position.x < -8f)
        {
            Destroy(gameObject);
        }
       
    }
    private void OnTriggerEnter2D(Collider2D disparo)
    {
        if (disparo.gameObject.CompareTag("ShootPlayer"))
        {
            Destroy(disparo.gameObject);
            IniciarDestruccion();    
            if(FindFirstObjectByType<Oleadas>() is Oleadas oleadas)
                oleadas.AumentarDificultad();
            if (FindFirstObjectByType< Score >() is Score score)
                score.AumentarScore();
        }
    }

    void IniciarDestruccion()
    { 
        Invoke("Destruir", 1f);
        Destroy(collider);
        linearVelocity = Vector3.zero;
        explosionSprite.SetActive(true);
        enemigoSprite.SetActive(false);
        sonidoExplosion.Play();
    }

    void Destruir()
    {
        Destroy(gameObject);

    }

}
