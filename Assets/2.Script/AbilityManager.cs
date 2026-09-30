using UnityEngine;

public class AbilityManager : MonoBehaviour
{

    //1. SplashBullet - 5발 당 1발씩 스플래쉬탄
    //2. CritcalChance - 10% 확률 데미지 2씩 적용
    //3. BounceShot 도탄 - 주변 적 찾아서 이동함
    //4. AttackPowerUp 공격력 상승
    //5. AttackSpeedUp 공격 속도 상승
    public SplashBulletAbility splashBulletAbility;
    public static AbilityManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;

    }

    public SplashBulletAbility GetSplashBulletCount()
    {



        return null;

    }

}


