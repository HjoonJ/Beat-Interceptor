using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class Player : MonoBehaviour
{
    public Bullet bulletPrefab;
    public Transform firePoint;
    float rotationY = 0;
    float rotationX = 0;
    public Camera mainCamera;
    public float rotationSensitive = 0.1f;

    public Bullet bullet;



    //public int attackPowerInitValue = 3; // 게임 데이터
    //public int attackPowerIncreaseValue= 2 ; // 게임 데이터

    public AbilityData[] abilityDatas;
    //public string abilityName;


    public int attackPower;
    public float attackSpeed;

    public List<Bullet> poolings = new List<Bullet>();
    

    public Color bulletColor;
    public string colorCode;

    //적 처치 수
    public int removedEnemyCount;
    public GameObject levelUpCanvas;
    public int playerLevel;
    public int gap = 3; //레벨업하기 위한 적 처치 수

    public Button powerUpButton;
    public Button speedUpButton;

    public int hp;

    //public string enemyColor;

    // 꺽쇠 안에는 데이터 타입만
    public Action<Color, string> changedColorListener;

    public static Player Instance { get; private set; }

    void Awake()
    {
        Instance = this;
        abilityDatas = Resources.LoadAll<AbilityData>("AbilityData");
    }

    void Start()
    {
        mainCamera = Camera.main;


        bulletColor = Color.red;
        colorCode = "red";
        //에임 색상 변경
        changedColorListener?.Invoke(Color.red, "red");
        removedEnemyCount = 0;
        playerLevel = 0;
        attackPower =5;

        

        UpdatePlayer();
    }



    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }


        if (Mouse.current.rightButton.isPressed)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            rotationY += mouseDelta.x;
            rotationX += mouseDelta.y * -1;
            //Debug.Log($"horizontalMove {horizontalMove}");
            mainCamera.transform.localEulerAngles = new Vector3(rotationX, rotationY, 0) * rotationSensitive;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }


        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            //총알 색상 변경
            Debug.Log("색상변경");
            bulletColor = Color.red;
            colorCode = "red";
            //에임 색상 변경
            changedColorListener?.Invoke(Color.red, "red");
        }
        else if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            Debug.Log("색상변경");
            bulletColor = Color.blue;
            colorCode = "blue";
            changedColorListener?.Invoke(Color.blue, "blue");
        }
        else if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            Debug.Log("색상변경");
            bulletColor = Color.green;
            colorCode = "green";
            changedColorListener?.Invoke(Color.green, "green");
        }

        else if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            UserManager.Instance.AddItem("tree", 1);

        }
    }

    public void UpdatePlayer()
    {

        AbilityData atkPowerData = GetAbilityData("AttackPower");
        AbilityData atkSpeedData = GetAbilityData("AttackSpeed");

        UserAbility aPUserAbility = UserManager.Instance.GetUserAbility("AttackPower");
        UserAbility aSUserAbility = UserManager.Instance.GetUserAbility("AttackSpeed");


        //attackPower = int.Parse(atkPowerData.initValue) + aPUserAbility.count * int.Parse(atkPowerData.increaseValue);
        //attackSpeed = float.Parse(atkSpeedData.initValue) * Mathf.Pow(1 - float.Parse(atkSpeedData.increaseValue), UserManager.Instance.attackSpeedUpgradeCount);

    }

    public AbilityData GetAbilityData(string abilityName)
    {
        for(int i = 0; abilityDatas.Length > 0; i++)
        {
            if (abilityDatas[i].key == abilityName)
            {
                return abilityDatas[i];
            }
        }

        return null;
    }

    public void RemovedEnemy()
    {
        removedEnemyCount++;
        if (removedEnemyCount == 5+ gap*playerLevel)
        {
            Time.timeScale = 0;
            levelUpCanvas.SetActive(true);
            playerLevel++;
            removedEnemyCount = 0;

            // 버튼을 누르면 타임스케일 1 되면서 게임 활성화 (캔버스 꺼짐)
        }
        
    }

    public void TakeDamage(int d)
    {
        hp -= d;

        if (hp <= 0)
        {
            ResultCanvas.Instance.SetResult(false);
        
        }
    }

    public void UpgradeAbility(string abilityName)
    {
        
        UserManager.Instance.UpgradeAbility(abilityName);
        UpdatePlayer();
    }

    private void OnTriggerEnter(Collider other)
    {
        
    }

    public void Shoot()
    {

        //Shoot을 누를때마다 1 상승시키고 5 도달하면 다시 0으로 전환
        
        //5 도달했을 때 신호 
        
        if (AbilityManager.Instance.splashBulletAbility.activate == true)
        {
            AbilityManager.Instance.splashBulletAbility.bulletCount++;


            if (AbilityManager.Instance.splashBulletAbility.bulletCount == 5)
            {
                AbilityManager.Instance.splashBulletAbility.bulletCount = 0;

                AbilityManager.Instance.splashBulletAbility.Execute();




                return;
            }

        }




        bool activePooling = false;

        for (int i=0; i < poolings.Count; i++)
        {
            if (poolings[i].gameObject.activeSelf == false)
            {
                bullet = poolings[i];
                poolings[i].gameObject.SetActive(true);
                activePooling = true;
                break;
            }

            
        }

        

        if (activePooling == false)
        {
            Bullet b = Instantiate(bulletPrefab);
            poolings.Add(b);
            bullet = b;
        }
        

        bullet.damage = attackPower;
        bullet.transform.position = firePoint.position;
        bullet.SetColor(bulletColor, colorCode);
        bullet.Fire(mainCamera.transform.forward);
        //bullet 한테 Vector3.forward를 전달!
    } 
}

[System.Serializable]
public class PlayerLevelData
{
    
}

//1. 5마리 적을 처치했을 때 레벨 업.



