using UnityEngine;
using UnityEngine.UI;

public class AimUI : MonoBehaviour
{
    //1. AimUI 색상 변경 (플레이어 총알 색상 변경에 따라)
    //2. 그걸 ChangedColor 함수에 적용
    public Image aimImage;

    void Start()
    {
        //Player에 changedColorListener에 ChangedColor를 담기
        Player.Instance.changedColorListener += ChangedColor;

        aimImage = GetComponent<Image>();
    }

    void ChangedColor(Color color, string colorCode)
    {
        aimImage.color = color;

    }
}
