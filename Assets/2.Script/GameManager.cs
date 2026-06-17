using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // 1. 적 생성 (5초에 1마리씩)
    // 2. 생성 위치 랜덤 (x(-2~2), y(1~2) 일정 범위에서 랜덤 z 고정 )
    // 3. EndLine 으로 날아오기 - Enemy 스크립트에서 진행
    public Enemy[] enemyPrefabs;
    public Transform startLine;
    public Transform endLine;

    public int scorePoint;

    public TMP_Text scoreText;




    public static GameManager Instance { get; private set; }


    void Start()
    {

        StartCoroutine(CoSpawn());
        scorePoint = 0;

    }

    
    void Awake()
    {
        Instance = this;
    }

    public void SpawnEnemy()
    {
        int randomNumber = Random.Range(0, enemyPrefabs.Length);
        Enemy spawnEnemy = Instantiate(enemyPrefabs[randomNumber]);


        Vector3 spawnPoint = new Vector3(Random.Range(-2f, 2f), Random.Range(1f, 1.5f), startLine.position.z);
        spawnEnemy.transform.position = spawnPoint;
    }

    public IEnumerator CoSpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(5);
            SpawnEnemy();
        }
    }

    public void AddScore()
    {
        scorePoint++;
        scoreText.text = scorePoint.ToString();
    }


}
