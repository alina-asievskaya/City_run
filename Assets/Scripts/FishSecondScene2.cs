using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishSecondScene2 : MonoBehaviour
{
    public TMP_Text totalFishText;

    void Start()
    {
        UpdateTotalFishCount(); 
    }

    public void UpdateTotalFishCount()
    {
        totalFishText.text += FishManager.Instance.fishes.ToString();
    }
}
