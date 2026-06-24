using UnityEngine;
using Mono.Data.Sqlite;
using System;
using System.IO;
using UnityEngine.UI;
using System.Runtime.InteropServices;
using System.Collections.Generic;

public class LeaderBoard : MonoBehaviour
{
    private SqliteConnection dbConnection;
    private string dbPath;

    private List<HighScore> highScores = new List<HighScore>();

    public GameObject scorePrefad;

    public Transform scoreParent;

    // Start is called before the first frame update
    void Start()
    {
        dbPath = Path.Combine(Application.dataPath, "DataBase.db");

        if (!File.Exists(dbPath))
        {
            // Если база данных не существует, копируем из Assets
            string sourcePath = Path.Combine(Application.dataPath, "DataBase.db"); // Путь к базе в Assets
            File.Copy(sourcePath, dbPath);
            Debug.Log("База данных скопирована в: " + dbPath);
        }
        else
        {
            Debug.Log("База данных уже существует по пути: " + dbPath);
        }

        OpenDatabase();
        //GetScores(); // Вызов метода для получения очков
        ShowScore();
    }

    private void OpenDatabase()
    {
        // Открытие соединения с базой данных
        dbConnection = new SqliteConnection($"URI=file:{dbPath}");
        try
        {
            dbConnection.Open();
            Debug.Log("Соединение с базой данных открыто.");
        }
        catch (Exception e)
        {
            Debug.LogError("Не удалось открыть соединение с базой данных: " + e.Message);
        }
    }

    private void GetScores()
    {
        highScores.Clear();
        string query = @"
    SELECT login, MAX(MaxMeters) as MaxMeters
    FROM FishingData 
    INNER JOIN Users ON FishingData.UserID = Users.ID 
    GROUP BY login 
    ORDER BY MaxMeters DESC";

        using (var command = new SqliteCommand(query, dbConnection))
        {
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    // Получаем login
                    string login = reader.GetString(0); // Получаем login

                    // Получаем MaxMeters с учетом возможного NULL
                    int maxMeters = reader.IsDBNull(1) ? 0 : reader.GetInt32(1); // Присвоение 0, если MaxMeters NULL

                    // Добавляем в список
                    highScores.Add(new HighScore(0, login, maxMeters)); // Передаем 0 для ID, если он не нужен
                    Debug.Log($"User: {login}, Max Meters: {maxMeters}");
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (dbConnection != null)
        {
            try
            {
                dbConnection.Close();
                Debug.Log("Соединение с базой данных закрыто.");
            }
            catch (Exception e)
            {
                Debug.LogError("Ошибка при закрытии соединения: " + e.Message);
            }
        }
    }

    private void ShowScore()
    {
        GetScores();
        for (int i = 0; i < highScores.Count; i++)
        {
            GameObject tmpObject = Instantiate(scorePrefad, scoreParent); // Убедитесь, что scoreParent назначен

            HighScore tmpScore = highScores[i];

            var highScoreScript = tmpObject.GetComponent<HighScoreScript>();
            if (highScoreScript != null)
            {
                highScoreScript.SetScore(tmpScore.Name, tmpScore.Score.ToString(), "#" + (i + 1).ToString());
            }
            else
            {
                Debug.LogError("HighScoreScript не найден на объекте " + tmpObject.name);
            }
        }
    }
}