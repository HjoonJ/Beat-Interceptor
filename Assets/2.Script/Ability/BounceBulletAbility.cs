using UnityEngine;

public class BounceBulletAbility : Ability
{

    //5초마다 총알을 바운스 형태로 발사 
    public int bulletCount = 5;

    public Bullet bounceBulletPrefab;

    public float timer; 

    public bool activate;

    public void Start()
    {
        
    }
    public void Update()
    {
        if (activate == false)
        {
            return;
        }
        
        timer += Time.deltaTime;


        if (timer > bulletCount)
        {
            timer = 0;
            Execute();
        }
    }

    public override void Execute()
    {
        Bullet bullet = Instantiate(bounceBulletPrefab);

        bullet.damage = Player.Instance.attackPower;
        bullet.transform.position = Player.Instance.firePoint.position;

        bullet.Fire(Player.Instance.mainCamera.transform.forward);
        //bullet 한테 Vector3.forward를 전달!
    }
}
