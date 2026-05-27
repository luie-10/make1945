using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score instance;
    public static int score = 0;
    public GameObject scoreText;
    private void Awake()
    {
        
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(gameObject);
        scoreText = GameObject.Find("ScoreText");

    }
    private void Update()
    {
        scoreText.GetComponent<TMP_Text>().text = "SCORE:\n " + score.ToString();
    }
}
