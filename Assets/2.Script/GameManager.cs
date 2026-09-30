using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //게임 3 Phase
    // stageLevel 1 - hp 3 , 5~6초 마다 적 생성 - 30초 , exp ,  ...... 
    // stageLevel 2 - hp 10, 4~5초 마다 적 생성 - 30초
    // stageLevel 3 - hp 20, 3~4초 마다 적 생성;

    // 5기 처치할떄마다 공격, 공격속도 업그레이드할 수 있게 처리

    public Enemy[] enemyPrefabs;
    public Transform startLine;
    public Transform endLine;

    public int scorePoint;

    public TMP_Text scoreText;

    public int level;
    public int maxLevel = 2;
    public float timer;

    
    public StageData stageData;

    public bool playing;

    public static GameManager Instance { get; private set; }


    void Awake()
    {
        Instance = this;

    }
    void Start()
    {
        
        stageData = StageManager.Instance.GetStageData(UserManager.Instance.selectedStage);
        playing = true;

        timer = 0;
        StartCoroutine(CoSpawn());
        scorePoint = 0;
        
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= stageData.playTime)
        {
            if (level == maxLevel)
            {
                //이때 현재 점수를 현재 Stage 유저 데이터에 저장하기

                //이때 현재 점수를 최고점인 경우만 남김.
                //GameManger -> UserManager 요청 
                // 지금
                UserManager.Instance.ClearStage(stageData.stage, scorePoint);
                ResultCanvas.Instance.SetResult(true);
                playing=false;

                //적 생성 중지 및 생성된 적 없애기.
                StopAllCoroutines();


                return;
            }
            level++;
            timer = 0;

        }

    }



    public void SpawnEnemy()
    {
        if (!playing)
            return;
        
        int randomNumber = Random.Range(0, enemyPrefabs.Length);
        Enemy spawnEnemy = Instantiate(enemyPrefabs[randomNumber]);

        spawnEnemy.hp = stageData.levelData[level].hp;

        Vector3 spawnPoint = new Vector3(Random.Range(-2f, 2f), Random.Range(1f, 1.5f), startLine.position.z);
        spawnEnemy.transform.position = spawnPoint;
    }



    public IEnumerator CoSpawn()
    {
        while (true)
        {
            float spawnTimer = Random.Range(stageData.levelData[level].spawnTimerRange.x, stageData.levelData[level].spawnTimerRange.y);

            yield return new WaitForSeconds(spawnTimer);
            SpawnEnemy();
        }
    }

    public void AddScore()
    {
        scorePoint++;
        scoreText.text = scorePoint.ToString();
    }

    public void OnClickedLobby()
    {
        SceneManager.LoadScene("LobbyScene");
    }


}



