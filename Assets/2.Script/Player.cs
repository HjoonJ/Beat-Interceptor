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
    
    public string enemyColor;
    


    void Start()
    {
        mainCamera = Camera.main;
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

        }
        else if (Keyboard.current.bKey.wasPressedThisFrame)
        {

        }
        else if (Keyboard.current.gKey.wasPressedThisFrame)
        {

        }
        else if (Keyboard.current.yKey.wasPressedThisFrame)
        {

        }

    }

    private void OnTriggerEnter(Collider other)
    {
        
    }

    public void Shoot()
    {
        Bullet bullet = Instantiate(bulletPrefab);
        bullet.transform.position = firePoint.position;

        bullet.Fire(mainCamera.transform.forward);
        //bullet 한테 Vector3.forward를 전달!
    } 
}
