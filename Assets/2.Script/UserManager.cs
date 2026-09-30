using System.Collections.Generic;
using UnityEngine;

public class UserManager : MonoBehaviour
{
    public static UserManager Instance { get; private set; }
    
    public UserData userData;

    public int selectedStage; // Lobby -> 게임씬으로 넘어갈때 어떤 스테이지 해야하는지 저장시키기.

    void Awake()
    {
        
        if (Instance == null)
        {
            Instance = this;
            return;
        }
        //
        //attackPowerUpgradeCount = PlayerPrefs.GetInt("AttackPowerUpgradeCount", 0);
        //attackSpeedUpgradeCount = PlayerPrefs.GetInt("AttackSpeedUpgradeCount", 0);
    }

    private void Start()
    {
        userData = new UserData();
        
        userData.nickName = "닉네임";
        userData.gold = 100;
        

        SaveManager.SaveData($"UserData", userData);

    }

    public void UpgradeAbility(string abilityName)
    {
        UserAbility userAbility = GetUserAbility(abilityName);
        userAbility.count++;
        SaveManager.SaveData($"UserData", userData);





        //if (abilityName == "attackPower")
        //{

        //    attackPowerUpgradeCount++;
        //    //데이터 저장
        //    PlayerPrefs.SetInt("AttackPowerUpgradeCount", attackPowerUpgradeCount);
        //    userData.attackPowerUpgradeCount = attackPowerUpgradeCount;
        //    SaveManager.SaveData($"UserData", userData);
        //}
        //if (abilityName == "attackSpeed")
        //{

        //    attackSpeedUpgradeCount++;
        //    PlayerPrefs.SetInt("AttackSpeedUpgradeCount", attackSpeedUpgradeCount);

        //}

    }

    public void AddItem(string name, int count)
    {
        for (int i = 0; i < userData.items.Count; i++)
        
        { 
            if (userData.items[i].name == name)
            {
                userData.items[i].count++;
                return;
            }
        
        }

        Item item = new Item();
        item.name = name;
        item.count = count;
        userData.items.Add(item);


    }

    public UserAbility GetUserAbility(string abilityName)
    {
        for (int i = 0; i < userData.abilities.Count; i++)
        {
            if (userData.abilities[i].name == abilityName)
            {
                return userData.abilities[i];
                
            }
            
        }



        UserAbility userAbility = new UserAbility();
        userAbility.name = abilityName;
        userAbility.count = 0;
        userData.abilities.Add(userAbility);
        SaveManager.SaveData($"UserData", userData);
        return userAbility;


    }

    public void ClearStage(int stage, int curScore)
    {

        UserStage userStage = GetUserStage(stage);

        if (curScore > userStage.score)
        {
            userStage.score = curScore;
        }


        SaveManager.SaveData($"UserData", userData);


    }

    public UserStage GetUserStage(int stage)
    {
        for (int i = 0; i < userData.userStages.Count; i++)
        {
            if (userData.userStages[i].stage == stage)
            {
                return userData.userStages[i];

            }

        }



        UserStage userStages = new UserStage();
        userStages.stage = stage;
        userStages.score = 0;
        userData.userStages.Add(userStages);
        SaveManager.SaveData($"UserData", userData);
        return userStages;


    }

}

//데이터(객체 class) -> JSON 형식으로 만듦

[System.Serializable]
public class UserData
{
    public string nickName;
    public int gold;

    public int attackPowerUpgradeCount;
    public int attackSpeedUpgradeCount;

    public List<UserStage> userStages = new List<UserStage>();


    public List<Item> items = new List<Item>();
    public List<UserAbility> abilities = new List<UserAbility>();
}

//아이템
[System.Serializable]
public class Item
{
    public string name;
    public int count;

}
//능력치

[System.Serializable]
public class UserAbility
{
    public string name;
    public int count;

}

[System.Serializable]
public class UserStage
{
    public int stage;
    public int score;

}
