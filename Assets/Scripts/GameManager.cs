using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Runtime.Serialization.Formatters.Binary;
using Random = UnityEngine.Random;
using System.IO;
using Mono.Data.Sqlite;
//using UnityEditor.Build;
using TMPro;

[Serializable]
public class  PlayerData
{
    public int FishCount;
    public int[] max;
    public int[] progress;
    public int[] currentProgress;
    public int[] reward;
    public string[] missionType;
    public int[] characterPrice;
}

public class GameManager : MonoBehaviour
{
    public static GameManager gm;
    public int FishCount;
    private MissionBase[] missions;

    public int[] characterPrice;
    public int characterIndex;

    private SqliteConnection dbConnection;
    private string dbPath;

    private int currentUserId;
    public TMP_Text fishCountText;

    private UIManager uiManager { get; }

    private void Awake()
    {
        if (gm == null)
        {
            gm = this;
        }
        else if (gm != this)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);

        dbPath = Path.Combine(Application.dataPath, "DataBase.db");
        dbConnection = new SqliteConnection($"URI=file:{dbPath}");
        EnsureConnectionOpen(); // Открываем соединение сразу в Awake

        missions = new MissionBase[2];

        for (int i = 0; i < missions.Length; i++)
        {
            GameObject newMission = new GameObject("Mission" + i);
            newMission.transform.SetParent(transform);
            MissionType[] missionType = { MissionType.SingleRun, MissionType.TotalMeter, MissionType.FishesSingleRun };
            int randomType = Random.Range(0, missionType.Length);
            switch (randomType)
            {
                case (int)MissionType.SingleRun:
                    missions[i] = newMission.AddComponent<SingleRun>();
                    break;
                case (int)MissionType.TotalMeter:
                    missions[i] = newMission.AddComponent<TotalMeters>();
                    break;
                case (int)MissionType.FishesSingleRun:
                    missions[i] = newMission.AddComponent<FishesSingleRun>();
                    break;
            }

            missions[i].Created();
        }
    }


    public void StartRun(int charIndex)
    {
        characterIndex = charIndex;
        SceneManager.LoadScene("Game");
        
    }

    public void EndRun()
    {
        SceneManager.LoadScene("Menu");
    }

    public MissionBase GetMission(int index)
    {
        return missions[index];
    }

    public void ExitGame()
    {
        Application.Quit();
        //Save();
        Debug.Log("игра закрылась");
        Debug.Log("количество монет");
       
        
    }

    public void GenerateMission(int i)
    {
        Destroy(missions[i].gameObject);

            GameObject newMission = new GameObject("Mission" + i);
            newMission.transform.SetParent(transform);
            MissionType[] missionType = { MissionType.SingleRun, MissionType.TotalMeter, MissionType.FishesSingleRun };
            int randomType = Random.Range(0, missionType.Length);
        if (randomType == (int)MissionType.SingleRun)
        {
            missions[i] = newMission.AddComponent<SingleRun>();

        }
        else if (randomType == (int)MissionType.TotalMeter)
        {
            missions[i] = newMission.AddComponent<TotalMeters>();

        }
        else if (randomType == (int)MissionType.FishesSingleRun)
        {
            missions[i] = newMission.AddComponent<FishesSingleRun>();

        }

        missions[i].Created();

        FindObjectOfType<Menu>().SetMission();
    }

    private void EnsureConnectionOpen()
    {
        if (dbConnection == null)
        {
            Debug.LogError("dbConnection is null. Make sure it is initialized before use.");
            return;
        }

        if (dbConnection.State != System.Data.ConnectionState.Open)
        {
            try
            {
                dbConnection.Open();
            }
            catch (Exception ex)
            {
                Debug.LogError("Ошибка при открытии соединения: " + ex.Message);
            }
        }
    }

    public void Save()
    {
        EnsureConnectionOpen();
        Menu menu = FindObjectOfType<Menu>();


        string userLogin = menu.loginText.text;
        int currentUserId = GetUserIdByLogin(userLogin);

        int fishCountToSave = FishCount;
        Debug.Log("Количество рыб: " + fishCountToSave);


        string updateQuery = @"
INSERT OR REPLACE INTO FishingData (UserID, FishCount, MaxMeters)
VALUES (@userId, @FishCount, @maxMeters);";

        using (var command = new SqliteCommand(updateQuery, dbConnection))
        {
            command.Parameters.AddWithValue("@userId", currentUserId);
            command.Parameters.AddWithValue("@FishCount", fishCountToSave);

            int currentGameProgress = GetCurrentGameProgress();
            command.Parameters.AddWithValue("@maxMeters", currentGameProgress);

            command.ExecuteNonQuery();
        }


        foreach (var characterId in characterPrice)
        {
            string insertCharacterQuery = "INSERT INTO PurchasedCharacters (UserID, CharacterID) VALUES (@userId, @characterId)";
            using (var command = new SqliteCommand(insertCharacterQuery, dbConnection))
            {
                command.Parameters.AddWithValue("@userId", currentUserId);
                command.Parameters.AddWithValue("@characterId", characterId);
                command.ExecuteNonQuery();
            }
        }

        Debug.Log("Данные успешно сохранены.");
    }

        //public void Save()
        //{
        //    EnsureConnectionOpen();
        //    Menu menu = FindObjectOfType<Menu>();

        //    // Получаем текущий логин из TMP_Text
        //    string userLogin = menu.loginText.text;
        //    int currentUserId = GetUserIdByLogin(userLogin);

        //    // Сохраняем FishCount
        //    int fishCountToSave = FishCount;
        //    Debug.Log("Количество рыб: " + fishCountToSave);

        //    // Обновляем FishCount
        //    string updateFishCountQuery = @"
        //    UPDATE FishingData
        //    SET FishCount = @FishCount
        //    WHERE UserID = @userId;";

        //    using (var command = new SqliteCommand(updateFishCountQuery, dbConnection))
        //    {
        //        command.Parameters.AddWithValue("@userId", currentUserId);
        //        command.Parameters.AddWithValue("@FishCount", fishCountToSave);
        //        command.ExecuteNonQuery();
        //    }

        //    // Обновляем MaxMeters только если новое значение больше
        //    int currentGameProgress = GetCurrentGameProgress();
        //    int currentMaxMeters = GetCurrentMaxMeters(currentUserId);

        //    if (currentGameProgress > currentMaxMeters)
        //    {
        //        string updateMaxMetersQuery = @"
        //        UPDATE FishingData
        //        SET MaxMeters = @maxMeters
        //        WHERE UserID = @userId;";

        //        using (var command = new SqliteCommand(updateMaxMetersQuery, dbConnection))
        //        {
        //            command.Parameters.AddWithValue("@userId", currentUserId);
        //            command.Parameters.AddWithValue("@maxMeters", currentGameProgress);
        //            command.ExecuteNonQuery();
        //        }
        //    }

        //    // Обновляем купленных персонажей
        //    foreach (var characterId in characterPrice)
        //    {
        //        string insertCharacterQuery = "INSERT INTO PurchasedCharacters (UserID, CharacterID) VALUES (@userId, @characterId)";
        //        using (var command = new SqliteCommand(insertCharacterQuery, dbConnection))
        //        {
        //            command.Parameters.AddWithValue("@userId", currentUserId);
        //            command.Parameters.AddWithValue("@characterId", characterId);
        //            command.ExecuteNonQuery();
        //        }
        //    }


        //    Debug.Log("Данные успешно обновлены.");
        //}

        private int GetCurrentMaxMeters(int userId)
    {
        int maxMeters = 0; // Значение по умолчанию
        string query = "SELECT MaxMeters FROM FishingData WHERE UserID = @userId";

        using (var command = new SqliteCommand(query, dbConnection))
        {
            command.Parameters.AddWithValue("@userId", userId);
            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    maxMeters = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                }
            }
        }
        return maxMeters;
    }


    // Пример метода для получения текущего прогресса только за одну игру
    private int GetCurrentGameProgress()
    {
        int totalCurrentProgress = 0;
        foreach (var mission in missions)
        {
            totalCurrentProgress += mission.currentProgress; // Суммируем текущее значение только за одну игру
        }
        return totalCurrentProgress; // Возвращаем сумму текущего прогресса
    }

   
    // Метод для получения UserID по логину
    private int GetUserIdByLogin(string login)
    {
        int userId = 0;
        string query = "SELECT ID FROM Users WHERE login = @login";

        using (var command = new SqliteCommand(query, dbConnection))
        {
            command.Parameters.AddWithValue("@login", login);
            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    userId = reader.GetInt32(0);
                }
            }
        }

        return userId;
    }

    // Предположим, что у вас есть метод для получения максимального расстояния
    private int GetMaxMeters()
{
    // Логика для получения максимального расстояния, например:
    int maxMeters = 0;
    foreach (var mission in missions)
    {
        maxMeters = Math.Max(maxMeters, mission.max); // Или другая логика для определения максимума
    }
    return maxMeters;
}

    public void Load()
    {
        EnsureConnectionOpen();

        Menu menu = FindObjectOfType<Menu>();
        if (menu == null)
        {
            Debug.LogError("Menu not found in the scene.");
            return;
        }

        string userLogin = menu.loginText.text;
        Debug.Log("Попытка загрузки данных для логина: " + userLogin);

        // Запрос для загрузки FishCount и MaxMeters
        string queryMission = @"
    SELECT FishCount, MaxMeters 
    FROM FishingData 
    INNER JOIN Users ON FishingData.UserID = Users.ID 
    WHERE Users.login = @login 
    ORDER BY FishingData.ID DESC LIMIT 1"; // Получаем последние данные

        using (var command = new SqliteCommand(queryMission, dbConnection))
        {
            command.Parameters.AddWithValue("@login", userLogin);
            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    FishCount = reader.IsDBNull(0) ? 0 : reader.GetInt32(0); // Проверяем на NULL
                    menu.coinsText.text = FishCount.ToString();
                    Debug.Log("Данные загружены: FishCount = " + FishCount);

                    // Загружаем MaxMeters
                    int maxMeters = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                    Debug.Log("Максимальные метры загружены: MaxMeters = " + maxMeters);

                    // Обновление UI или других переменных для MaxMeters
                    // Например, если у вас есть текстовое поле для отображения метров:
                    // menu.maxMetersText.text = maxMeters.ToString();
                }
                else
                {
                    Debug.LogWarning("No data found for login: " + userLogin);
                }
            }
        }
    }

    //    public void Load()
    //{
    //    EnsureConnectionOpen();

    //    Menu menu = FindObjectOfType<Menu>();
    //    if (menu == null)
    //    {
    //        Debug.LogError("Menu not found in the scene.");
    //        return;
    //    }

    //    string userLogin = menu.loginText.text;
    //    Debug.Log("Попытка загрузки данных для логина: " + userLogin);

    //    // Запрос для загрузки FishCount
    //    string queryMission = "SELECT FishCount FROM FishingData INNER JOIN Users ON FishingData.UserID = Users.ID WHERE Users.login = @login";
    //    using (var command = new SqliteCommand(queryMission, dbConnection))
    //    {
    //        command.Parameters.AddWithValue("@login", userLogin);
    //        using (var reader = command.ExecuteReader())
    //        {
    //            if (reader.Read())
    //            {
    //                FishCount = reader.GetInt32(0);
    //                menu.coinsText.text = FishCount.ToString();
    //                Debug.Log("Данные загружены: FishCount = " + FishCount);
    //            }
    //            else
    //            {
    //                Debug.LogWarning("No data found for login: " + userLogin);
    //            }
    //        }
    //    }

    //        // Запрос для загрузки купленных персонажей
    //        foreach (var characterId in characterPrice)
    //        {
    //            string insertCharacterQuery = "INSERT INTO PurchasedCharacters (UserID, CharacterID) VALUES (@userId, @characterId)";
    //            using (var command = new SqliteCommand(insertCharacterQuery, dbConnection))
    //            {
    //                command.Parameters.AddWithValue("@userId", currentUserId);
    //                command.Parameters.AddWithValue("@characterId", characterId);
    //                command.ExecuteNonQuery();
    //            }
    //        }

    //    }

    public void StartMissions()
    {
        for (int i = 0; i < 2; i++)
        {
            missions[i].RunStart();
        }
    }

    void Start()
    {
        Load();
        dbPath = Path.Combine(Application.dataPath, "DataBase.db");
        EnsureConnectionOpen();
        fishCountText = FindObjectOfType<TMP_Text>();
    }

}
