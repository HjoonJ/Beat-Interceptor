using UnityEngine;

public class AbilityPanel : MonoBehaviour
{
    public string abilityName;


    
    public void OnClickedBtn()
    {
        Player.Instance.UpgradeAbility(abilityName);

    }
}
