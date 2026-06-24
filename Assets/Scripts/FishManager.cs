using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

public class FishManager : MonoBehaviour
{
    public static FishManager Instance { get; private set; }
    public TMP_Text fishes {  get; private set; }
    public int totalFishes = 0;

    //public TMP_Text fishCountText;
    //public TMP_Text maxMetersText;

    //void Start()
    //{
    //    fishCountText.text = PlayerData.Instance.FishCount.ToString();
    //    maxMetersText.text = PlayerData.Instance.MaxMeters.ToString();
    //}

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddFish(int count)
    {
        totalFishes += count;
        Debug.Log("Общее количество собранных рыбок: " + totalFishes); 
    }

    public int GetTotalFishes()
    {
        return totalFishes; 
    }

}
