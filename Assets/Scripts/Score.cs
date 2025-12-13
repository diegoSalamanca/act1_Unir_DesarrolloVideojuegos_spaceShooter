//Código desarrollado por: Diego Salamanca para la asignatura Desarrollo de videojuegos
//Master universitario en Diseño  y Desarrollo de Videojuegos
//Universidad Internacional de la Rioja España 

using UnityEngine;

public class Score: MonoBehaviour
{
    [Header("Puntaje")]
    [SerializeField] TMPro.TextMeshProUGUI textoScore;
    [SerializeField] int scoreIncremento;
    [SerializeField] int score = 0;

    public void AumentarScore()
    {
        score += scoreIncremento;
        textoScore.text = score.ToString();
    }

    public void ResetScore()
    {
        score = 0;
        textoScore.text = score.ToString();
    }

}
