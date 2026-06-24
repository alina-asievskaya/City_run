using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using static Databasemanager;

public class Menu : MonoBehaviour
{
    public TMP_Text[] missionDescription, missionReward, missionProgress;
    public GameObject[] rewardButton;
    public TMP_Text coinsText;
    public TMP_Text priceText;
    public GameObject[] characters;
    public Button buyCharacter;

    public TMP_Text loginText;
    public TMP_Text metersText;

    private int characterIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        SetMission();
        UpdateCoins(GameManager.gm.FishCount);
        UpdateLogin();
        //GameManager.gm.Save();
    }

    // Update is called once per frame
    void UpdateLogin()
    {
        loginText.text = UserData.UserLogin;
    }


    public void UpdateCoins(int coins)
    {
        coinsText.text = coins.ToString();

    }

    public void StartRun()
    {
        if (GameManager.gm.characterPrice[characterIndex] <= GameManager.gm.FishCount)
        {
            GameManager.gm.FishCount -= GameManager.gm.characterPrice[characterIndex];
            GameManager.gm.characterPrice[characterIndex] = 0;
            GameManager.gm.Save();
            GameManager.gm.StartRun(characterIndex);
        }

    }

    public void SetMission()
    {
        for (int i = 0; i  < 2; i++)
        {
            MissionBase mission = GameManager.gm.GetMission(i);
            missionDescription[i].text = mission.GetMissionDescription();
            missionReward[i].text = "Reword: " + mission.reward;
            missionProgress[i].text = mission.progress + mission.currentProgress + " / " + mission.max;
            if (mission.GetMissionComplete())
            {
                rewardButton[i].SetActive(true);
            }
        }
    }

    public void GetReward(int missionIndex)


     {
        GameManager.gm.FishCount += GameManager.gm.GetMission(missionIndex).reward;
        UpdateCoins(GameManager.gm.FishCount);
        rewardButton[missionIndex].SetActive(false);
        GameManager.gm.GenerateMission(missionIndex);
    }

    public void ChangeCharacter(int index)
    {
        characterIndex += index;

        // Обработка выхода за границы массива
        if (characterIndex >= characters.Length)
        {
            characterIndex = 0;
        }
        else if (characterIndex < 0)
        {
            characterIndex = characters.Length - 1;
        }

        // Переключение видимости персонажей
        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].SetActive(i == characterIndex);
        }

        // Проверка стоимости персонажа
        int characterCost = GameManager.gm.characterPrice[characterIndex];
        if (characterCost > 0)
        {
            priceText.text = characterCost.ToString();

            // Проверка, достаточно ли рыб для покупки
            if (GameManager.gm.FishCount < characterCost)
            {
                priceText.color = Color.red;
                buyCharacter.gameObject.SetActive(false);// Меняем цвет текста на красный, если недоступен
                                                                    // Здесь можно также добавить логику для отключения кнопки покупки
            }
            else
            {
                priceText.color = Color.black;
                buyCharacter.gameObject.SetActive(true);
                // Возвращаем цвет текста к нормальному
                // Здесь можно также добавить логику для включения кнопки покупки
            }
        }
        else
        {
            priceText.text = "";
            buyCharacter.gameObject.SetActive(false);// Если цена 0, можно скрыть текст
        }
    }
    public void PriceButton()
    {
        // Проверяем, достаточно ли монет для покупки
        int characterCost = GameManager.gm.characterPrice[characterIndex];
        if (characterCost <= GameManager.gm.FishCount)
        {
            // Скрываем кнопку и очищаем текст цены
            buyCharacter.gameObject.SetActive(false);
            priceText.text = "";

            // Здесь можно добавить логику для уменьшения количества рыб
            GameManager.gm.FishCount -= characterCost;
            GameManager.gm.characterPrice[characterIndex] = 0; // Обнуляем цену после покупки
            UpdateCoins(GameManager.gm.FishCount); // Обновляем текст с количеством рыб
        }
        else
        {
            Debug.Log("Недостаточно рыб для покупки персонажа.");
        }
    }

    //public void SelectCharacter()
    //{
    //    // Проверяем, что цена пустая и кнопка покупки не активна
    //    if (priceText.text == "" && !buyCharacter.gameObject.activeSelf)
    //    {
    //        SelectedCharacterButton.gameObject.SetActive(true);
    //        SelectButton.gameObject.SetActive(false);
    //        // GameManager.gm.StartRun(characterIndex); // Раскомментируйте, если хотите сразу начать игру
    //    }

    //}

}
