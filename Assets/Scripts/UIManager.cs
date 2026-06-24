using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using System.Text;

public class UIManager : MonoBehaviour
{
public Image[] lifeHearts;
public TMP_Text coinText;
public GameObject gameOverPanel;
public TMP_Text scoreText;
public GameObject ImageMagnet;
public TMP_Text MagnetText;
public GameObject ImageMultiply;
public TMP_Text MultiplyText;


    public TMP_Text totalFishText;

    public bool PauseGame;
public GameObject pauseGameMenu;

    public void UpdateLives(int lives)
{
  for(int i = 0; i < lifeHearts.Length; i++)
  {
   if( lives > i)
   {
    lifeHearts[i].color = Color.white;
   }
   else
   {
   lifeHearts[i].color = Color.black;

   }
  }
    }

 public void UpdateCoins(int coin)
 {
   coinText.text = coin.ToString();
 }


    public void UpdateMagnet(int timeMagnet)
    {
        MagnetText.text = timeMagnet.ToString();
    }

    public void UpdateMultiply(int timeMultiply)
    {
        MultiplyText.text = timeMultiply.ToString();
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score + "m";
    }


    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (PauseGame)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseGameMenu.SetActive(false);
        Time.timeScale = 1.0f;
        PauseGame = false;
    } 

    public void Pause()
    {
        pauseGameMenu.SetActive(true);
        Time.timeScale = 0f;
        PauseGame = true;
    }

    public void Loadmenu()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("Menu");
    }

    
}
