using System.Collections.Generic;
using UnityEngine;

public class BreakArea : MonoBehaviour
{
    //1. BreakArea 에 들어오는 Enemy를 넣을 리스트만들기 (리스트를 변수 형태로)
    //1-1 온트리거엔터에 들어오는 Enemy 를 리스트에 삽입
    //1-2 온트리거엑싯이 적용되는 Enemy 는 리스트에서 제외

    public List<Enemy> enemyList = new List<Enemy>();
    public static BreakArea Instance { get; private set; }

    void Start()
    {
        
    }

    
    void Awake()
    {
        Instance = this;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("브레이크에리어 충돌0");
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            Debug.Log("브레이크에리어 충돌1");
            Enemy enemy = other.gameObject.GetComponent<Enemy>();
            if (enemyList.Contains(enemy))
                return;

            Debug.Log("브레이크에리어 충돌2");
            enemyList.Add(enemy);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            Enemy enemy = other.gameObject.GetComponent<Enemy>();
            if (!enemyList.Contains(enemy))
                return;

            enemyList.Remove(enemy);
        }
    }
}
