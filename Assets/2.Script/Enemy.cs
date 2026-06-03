using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public int hp;

    void Start()
    {
        // 배속하는 코드 - 1배속 현재
        Time.timeScale = 1;
    }

    
    void Update()
    {
        //Time.deltaTime - 프레임이 불릴 때 양 프레임간의 사이 시간
        transform.position += Vector3.back * speed * Time.deltaTime;

    }
}
