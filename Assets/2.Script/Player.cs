using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class Player : MonoBehaviour
{
    public Bullet bulletPrefab;
    public Transform firePoint;
    float rotationY = 0;
    float rotationX = 0;
    Camera mainCamera;
    public float rotationSensitive = 0.1f;

    public Bullet bullet;

    public Color bulletColor;
    public string colorCode;

    //public string enemyColor;

    // 꺽쇠 안에는 데이터 타입만
    public Action<Color, string> changedColorListener;

    public static Player Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        mainCamera = Camera.main;


        bulletColor = Color.red;
        colorCode = "red";
        //에임 색상 변경
        changedColorListener?.Invoke(Color.red, "red");
    }

    private void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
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
        

    }

    private void OnTriggerEnter(Collider other)
    {
        
    }

    public void Shoot()
    {
        Bullet b = Instantiate(bulletPrefab);
        bullet = b;
        bullet.transform.position = firePoint.position;
        bullet.SetColor(bulletColor, colorCode);
        bullet.Fire(mainCamera.transform.forward);
        //bullet 한테 Vector3.forward를 전달!
    } 
}
