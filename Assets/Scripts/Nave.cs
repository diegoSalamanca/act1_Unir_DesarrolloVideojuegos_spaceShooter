//Código desarrollado por: Diego Salamanca para la asignatura Desarrollo de videojuegos
//Master universitario en Diseño  y Desarrollo de Videojuegos
//Universidad Internacional de la Rioja España 

using UnityEngine;
using UnityEngine.InputSystem;


public class Nave : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] float velocidad = 100f;
    [SerializeField] float aceleracion = 300f;

    [Header("Controles")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;

    [Header("Disparos")]
    [SerializeField] private float ratioDisparo;
    [SerializeField] private GameObject shootPrefab;
    [SerializeField] private GameObject spawnPoint;
    private float temporizador = 0.3f;    

    [Header("Enemigos")]
    [SerializeField] GameObject  enemigos;

    [Header("UI")]
    [SerializeField] GameObject startScreen, gameOverScreen;

    [Header("Sonidos")]
    [SerializeField] AudioSource sonidoDisparo;

   

    private void OnEnable()
    {

        move.action.Enable();
        shoot.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shoot.action.started += OnShoot;
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        temporizador += 1 * Time.deltaTime;
        if (temporizador > ratioDisparo)
        {
            Instantiate(shootPrefab, spawnPoint.transform.position, Quaternion.identity);
            temporizador = 0;
            sonidoDisparo.Play();
        }
    }

    Vector2 currentVelocity = Vector2.zero;
    const float rawMoveThresholdForBraking = 1f;
    void Update()
    {
        temporizador += 1 * Time.deltaTime;
        Movimiento();
        DelimitarMovimiento();        
    }

    void Movimiento()
    {
        if (rawMove.magnitude < rawMoveThresholdForBraking)
        {
            currentVelocity *= 0.1f * Time.deltaTime;
        }

        currentVelocity += rawMove * aceleracion * Time.deltaTime; // m/s * s = m/s

        float linerVelocity = currentVelocity.magnitude;
        linerVelocity = Mathf.Clamp(linerVelocity, 0, velocidad);
        currentVelocity = currentVelocity.normalized * linerVelocity;

        transform.Translate(currentVelocity * Time.deltaTime);
    }
    void DelimitarMovimiento()
    {
        float xClamped = Mathf.Clamp(transform.position.x, -6.5f, 6.5f);
        float yClamped = Mathf.Clamp(transform.position.y, -4.41f, 4.41f);
        transform.position = new Vector3(xClamped, yClamped, 0);
    }
  

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
          GameOver();
        }
    }

    private void OnDisable()
    {
        move.action.Disable();
        shoot.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shoot.action.started -= OnShoot;
    }

    Vector2 rawMove;
    private void OnMove(InputAction.CallbackContext obj)
    {
        rawMove = obj.ReadValue<Vector2>();
    }


    public void GameOver()
    {
        gameObject.SetActive(false);
        gameOverScreen.SetActive(true);
        enemigos.SetActive(false);
    }

   
}
