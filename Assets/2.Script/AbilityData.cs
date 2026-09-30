using UnityEngine;

[CreateAssetMenu(menuName = "Game/AbilityData", fileName = "AbilityData")]
public class AbilityData : ScriptableObject
{
    public string key;

    //%로 처리하는 경우(스피드) : Init값은 3인 경우 3초마다 1번씩 증가,
    //Increase값은 0.1로 설정 시 10% 빨라지게 만들기 0.9*0.9....
    
    public string initValue;
    public string increaseValue;

}
