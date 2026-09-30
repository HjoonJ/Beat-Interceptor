using System.Collections;
using UnityEngine;

public class SplashBulletAbility : Ability
{
    //SplashBullet - 5발 당 1발씩 스플래쉬탄
    //SplashBullet 프리팹 형태로
    
    //5발 째 스플래쉬데미지 
    public int bulletCount = 0;

    //5발 째 총알을 스플래쉬 형태로 교체 
    
    
    public SplashBullet splashBulletPrefab;


    public bool activate;
    
    public override void Execute()
    {
        StartCoroutine(CoExecute());
        
        //bullet 한테 Vector3.forward를 전달!
    }

    public IEnumerator CoExecute()
    {
        // 레벨에 따라 반복하고 종료
        int count = 0;

        while(true)
        {

            if (count == level)
            {
                break;
            }
            count++;

            yield return new WaitForSeconds(0.2f);

            SplashBullet bullet = Instantiate(splashBulletPrefab);

            bullet.damage = Player.Instance.attackPower;
            bullet.transform.position = Player.Instance.firePoint.position;

            bullet.Fire(Player.Instance.mainCamera.transform.forward);

        }
        
        
    }


} 
   
