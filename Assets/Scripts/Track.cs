using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Track : MonoBehaviour
{
    public GameObject[] obstacles;
    public Vector2 numberOfObstacles;
    public GameObject coin;
    public Vector2 numberOfCoins;
    public GameObject magnet;
    public Vector2 numberOfMagnet;
    public GameObject multiply;
    public Vector2 numberOfMultiply;

    public List<GameObject> newObstacles;
    public List<GameObject> newCoins;
    public List<GameObject> newMagnet;
    public List<GameObject> newMultiply;

    // Start is called before the first frame update
    void Start()
    {
        int newNumberOfObstacles = (int)Random.Range(numberOfObstacles.x, numberOfObstacles.y);
        int newNumberOfCoins = (int)Random.Range(numberOfCoins.x, numberOfCoins.y);

        for(int i=0; i< newNumberOfObstacles; i++)
        {
            newObstacles.Add(Instantiate(obstacles[Random.Range(0, obstacles.Length)], transform));
            newObstacles[i].SetActive(false);
        }

        for(int i = 0; i < newNumberOfCoins; i++)
        {
            newCoins.Add(Instantiate(coin, transform));
            newCoins[i].SetActive(false);
        }

        PositionObstacles();
        PositionCoins();
        PositionMagnet();

    }

    void PositionObstacles()
    {
        for(int i=0; i< newObstacles.Count; i++)
        {
           float posZMin = (297f / newObstacles.Count) + (297f / newObstacles.Count) * i;
           float posZMax = (297f / newObstacles.Count) + (297f / newObstacles.Count) * i +1;
           newObstacles[i].transform.localPosition = new Vector3(0, 0, Random.Range(posZMin, posZMax));
           newObstacles[i].SetActive(true);
            if (newObstacles[i].GetComponent<ChangeLane>() != null)
            {
                newObstacles[i].GetComponent<ChangeLane>().PositionLane();
            }
        }
    }

    void PositionCoins()
    {
      float minZPos = 10f;
      for(int i = 0; i < newCoins.Count; i++)
      {
        float maxZPos = minZPos + 5f;
        float randomZPos = Random.Range(minZPos, maxZPos);
        newCoins[i].transform.localPosition = new Vector3(transform.position.x, transform.position.y , randomZPos);
        newCoins[i].SetActive(true);
         newCoins[i].GetComponent<ChangeLane>().PositionLane();
        minZPos = randomZPos + 1;
      }
    }   

    void PositionMagnet()
    {
        float minZPos = 200f; 
        int magnetsToSpawn = Mathf.FloorToInt(numberOfMagnet.x / 5); 

        for (int i = 0; i < magnetsToSpawn; i++) 
        {
            float randomX = Random.Range(-1f, 1f); 
            float maxZPos = minZPos + 50f; 
            float randomZPos = Random.Range(minZPos, maxZPos); 

            GameObject newMagnetObject = Instantiate(magnet, transform);
            newMagnetObject.transform.localPosition = new Vector3(randomX, 0, randomZPos); 
            newMagnetObject.SetActive(true); 

            minZPos = randomZPos + 100f; 
        }
    }

    void PositionMultiply()
    {
        float minZpos = 200f;
        int multiplyToSpawn = Mathf.FloorToInt(numberOfMultiply.x / 7);

        for (int i = 0; i < multiplyToSpawn; i++)
        {
            float randomX = Random.Range(-1f, 1f);
            float maxZPos = minZpos + 50f;
            float randomZPos = Random.Range(minZpos, maxZPos);

            GameObject newMultiplyObject = Instantiate(multiply, transform);
            newMultiplyObject.transform.localPosition = new Vector3( randomX, 0, randomZPos);
            newMultiplyObject.SetActive(true);

            minZpos = randomZPos + 150f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Player>().IncreaseSpeed();
            transform.position = new Vector3(0, 0, transform.position.z + 294 * 2);
            //Invoke("PositionObstacles", 5f);
            PositionObstacles();
            PositionCoins();
            PositionMagnet();
            PositionMultiply();
        }
    }

}
