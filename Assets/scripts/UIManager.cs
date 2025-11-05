using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text scoreText;

    void Update()
    {
        scoreText.text = "Puntaje: " + GameManager.instance.score;
    }
}