using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class Player : MonoBehaviour
{
    public Bullet bulletPrefab;
    public Transform firePoint;
    
    void Start()
    {
        
    }

    private void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        
    }

    public void Shoot()
    {
        Bullet bullet = Instantiate(bulletPrefab);
        bullet.transform.position = firePoint.position;

        bullet.Fire(Vector3.forward);
        //bullet 한테 Vector3.forward를 전달!
    } 
}
