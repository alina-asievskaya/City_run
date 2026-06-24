using UnityEngine;
using Mono.Data.Sqlite;
using System;
using UnityEngine.UI;
using System.IO;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class Databasemanager : MonoBehaviour
{
    private SqliteConnection dbConnection;
    private string dbPath;

    private UIManager uiManager;
    public GameObject message;

    public TMP_InputField loginInput; // Поле для ввода логина
    public TMP_InputField passwordInput; // Поле для ввода пароля
    public TMP_InputField passwordInputTest; //полк для проверки ввода пароля
    public TMP_Text messageText; // Поле для вывода сообщений
    public TMP_Text fishCountText; // Для отображения количества рыб
    public TMP_Text maxMetersText; // Для отображения максимальных метров
    public Button registerButton; // Кнопка регистрации
    public Button loginButton; // Кнопка входа

    // Start is called before the first frame update
    void Start()
    {
        passwordInput.contentType = TMP_InputField.ContentType.Password;
        passwordInput.ForceLabelUpdate();

        passwordInputTest.contentType = TMP_InputField.ContentType.Password;
        passwordInputTest.ForceLabelUpdate();

        // Путь к базе данных в persistentDataPath
        dbPath = Path.Combine(Application.dataPath, "DataBase.db");

        // Проверяем, существует ли база данных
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

        OpenDatabase(dbPath);
    }

    private void OpenDatabase(string dbPath)
    {
        // Открытие соединения с базой данных
        dbConnection = new SqliteConnection($"URI=file:{dbPath}");
        try
        {
            dbConnection.Open();
            Debug.Log("Соединение с базой данных открыто.");
            CreateTables(); // Вызов метода создания таблиц
        }
        catch (Exception e)
        {
            Debug.LogError("Не удалось открыть соединение с базой данных: " + e.Message);
        }
    }

    private void CreateTables()
    {
        string createUsersTableQuery = @"
        CREATE TABLE IF NOT EXISTS Users (
            ID INTEGER PRIMARY KEY AUTOINCREMENT,
            login TEXT NOT NULL UNIQUE,
            password TEXT NOT NULL
        )";

        string createFishingDataTableQuery = @"
        CREATE TABLE IF NOT EXISTS FishingData (
            ID INTEGER PRIMARY KEY AUTOINCREMENT,
            UserID INTEGER,
            FishCount INTEGER,
            MaxMeters INTEGER,
            FOREIGN KEY (UserID) REFERENCES Users(ID)
        )";

        // Новая таблица для хранения купленных персонажей
        string createCharactersTableQuery = @"
        CREATE TABLE IF NOT EXISTS PurchasedCharacters (
            ID INTEGER PRIMARY KEY AUTOINCREMENT,
            UserID INTEGER,
            CharacterID INTEGER,
            FOREIGN KEY (UserID) REFERENCES Users(ID)
        )";

        using (var command = new SqliteCommand(createUsersTableQuery, dbConnection))
        {
            command.ExecuteNonQuery();
        }

        using (var command = new SqliteCommand(createFishingDataTableQuery, dbConnection))
        {
            command.ExecuteNonQuery();
        }

        using (var command = new SqliteCommand(createCharactersTableQuery, dbConnection))
        {
            command.ExecuteNonQuery();
        }
    }

    public void RegisterUser()
    {
        string login = loginInput.text.Trim();
        string password = passwordInput.text.Trim();
        string passwordTest = passwordInputTest.text.Trim();
        passwordInputTest.gameObject.SetActive(true);
        message.SetActive(true);

        if (IsLoginExists(login))
        {
            messageText.text = "This login already exists";
            return;
        }

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordTest))
        {
            messageText.text = "All fields must be filled in";
            return;
        }

        if (!IsValidPassword(password))
        {
            messageText.text = "Password must be at least 8 characters long and contain letters and digits.";
            return;
        }

        if (password != passwordTest)
        {
            messageText.text = "Passwords don't match";
            return;
        }

        string insertUserQuery = "INSERT INTO Users (login, password) VALUES (@login, @password)";
        using (var command = new SqliteCommand(insertUserQuery, dbConnection))
        {
            command.Parameters.AddWithValue("@login", login);
            command.Parameters.AddWithValue("@password", password);
            command.ExecuteNonQuery();

            messageText.text = "The user has been successfully registered. Press <Sign in>";
        }
    }

    // Метод для проверки валидности пароля
    private bool IsValidPassword(string password)
    {
        if (password.Length < 8)
            return false;

        bool hasLetter = false;
        bool hasDigit = false;

        foreach (char c in password)
        {
            if (char.IsLetter(c) && (char.IsLower(c) || char.IsUpper(c)))
            {
                hasLetter = true;
            }
            else if (char.IsDigit(c))
            {
                hasDigit = true;
            }
        }

        return hasLetter && hasDigit;
    }

    private bool IsLoginExists(string login)
    {
        string query = "SELECT COUNT(*) FROM Users WHERE login = @login";
        using (var command = new SqliteCommand(query, dbConnection))
        {
            command.Parameters.AddWithValue("@login", login);
            return (long)command.ExecuteScalar() > 0;
        }
    }

    public static class UserData
    {
        public static string UserLogin { get; set; }
    }


    public void LoginUser()
    {
        string login = loginInput.text.Trim();
        string password = passwordInput.text.Trim();

        string query = "SELECT COUNT(*) FROM Users WHERE login = @login AND password = @password";
        using (var command = new SqliteCommand(query, dbConnection))
        {
            command.Parameters.AddWithValue("@login", login);
            command.Parameters.AddWithValue("@password", password);
            long userCount = (long)command.ExecuteScalar();

            if (userCount > 0)
            {
                UserData.UserLogin = login;
                message.SetActive(true);
                messageText.text = "Successful entry!";
                SceneManager.LoadScene("Menu");
               
            }
            else
            {
                message.SetActive(true);
                messageText.text = "Invalid login or password";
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
                Debug.Log("Database connection closed.");
            }
            catch (Exception e)
            {
                Debug.LogError("Error closing database connection: " + e.Message);
            }
        }
    }
}