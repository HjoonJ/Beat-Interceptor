using UnityEngine;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance { get; private set; }
    public StageData[] stageDatas;

    
    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            return;
        }
        
        
    }

    public StageData GetStageData(int stage)
    {
        for (int i = 0; i < stageDatas.Length; i++) 
        { 
            if (stageDatas[i].stage == stage)
            {
                return stageDatas[i];
            }
        
        
        }
        
        return null;
    }

    
}
[System.Serializable] //직열화

public class StageData //스테이지 별 클리어 기준
{
    public int stage;
    public int clearScore;
    public float playTime;
    //public int[] hps = new int[3];
    //public Vector2[] spawnTimerRanges = new Vector2[3];

    public LevelData[] levelData = new LevelData[3];

    

}

[System.Serializable]
public class LevelData
{
    public int level;

    public int hp;
    public Vector2 spawnTimerRange;


}