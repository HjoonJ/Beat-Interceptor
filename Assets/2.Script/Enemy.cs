using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public int hp;
    public string color;

    void Start()
    {
        // 배속하는 코드 - 1배속 현재
        Time.timeScale = 1;
    }

    
    void Update()
    {
        //Time.deltaTime - 프레임이 불릴 때 양 프레임간의 사이 시간
        if (GameManager.Instance.playing == false)
            return;

        transform.position += Vector3.back * speed * Time.deltaTime;

        if (transform.position.z - Player.Instance.transform.position.z <= 0)
        {
            Player.Instance.TakeDamage(1);
            Destroy(gameObject);
            return;
        }

    }


    public void TakeDamage(int damage)
    {
        hp -= damage;

        for (int i=0; i < BreakArea.Instance.enemyList.Count; i++)
        {
            //이 안에 현재 객체가 있어야 때릴 수 있음
            Debug.Log("브레이크에리어 안에서 피격");
            if (BreakArea.Instance.enemyList[i] == this)
            {
                
                if (hp <= 0)
                {
                    GameManager.Instance.AddScore();

                    BreakArea.Instance.enemyList.Remove(this);
                    //BreakArea.Instance.enemyList.RemoveAt(i);
                    Destroy(gameObject);
                    
                    Player.Instance.RemovedEnemy();
                }
                return;
            }
            
        }
        
        

    }
}
