using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HighScoreScript : MonoBehaviour
{
    public GameObject scoreTextObject;  // Переименуйте для ясности
    public GameObject scoreNameTextObject; // Переименуйте для ясности
    public GameObject rankTextObject; // Переименуйте для ясности

    public void SetScore(string name, string score, string rank)
    {
        if (scoreTextObject != null)
            scoreTextObject.GetComponent<TMP_Text>().text = score;
        else
            Debug.LogError("scoreTextObject не назначен!");

        if (scoreNameTextObject != null)
            scoreNameTextObject.GetComponent<TMP_Text>().text = name;
        else
            Debug.LogError("scoreNameTextObject не назначен!");

        if (rankTextObject != null)
            rankTextObject.GetComponent<TMP_Text>().text = rank;
        else
            Debug.LogError("rankTextObject не назначен!");
    }
}
