using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exit : MonoBehaviour
{
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("игра закрылась");
        Debug.Log("количество монет");


    }
}
