using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public Text timeText;
    public Text scoreText;

    void Start()
    {

    }

    void Update()
    {
        timeText.text = $"{GameManager.instance.gameTime}";
        scoreText.text = $"{GameManager.instance.score}";
    }
}
