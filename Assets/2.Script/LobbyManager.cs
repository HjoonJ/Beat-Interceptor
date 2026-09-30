using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LobbyManager : MonoBehaviour
{
    public int stage;

    public TMP_Text stageText;

    public GameObject leftButton;
    public GameObject rightButton;

    public void Start()
    {
        stage = 1;
        

        leftButton.SetActive(false);
        UpdateLobby();
    }

    public void UpdateLobby()
    {

        stageText.text = stage.ToString();
        rightButton.SetActive(true);
        leftButton.SetActive(true);
        
        if (stage == 1)
        {
            leftButton.SetActive(false);

        }
        
        if (stage == StageManager.Instance.stageDatas[StageManager.Instance.stageDatas.Length - 1].stage)
        {
            rightButton.SetActive(false);

        }


    }


    public void OnClickedPlay()
    {
        UserManager.Instance.selectedStage = stage;
        
        
        
        if (stage == 1)
        {
            SceneManager.LoadScene("GameScene");
        }

        else
        {
            // 유저 데이터에서 stage -1 이 클리어됐는지 확인 
            // 유저 데이터에 접근 -> stage -1 에 해당하는 데이터 (몇점인지)
            // 게임 데이터에 접근 -> 스테이지 별 클리어 기준점수를 가져와서 유저 데이터와 비교
            
            UserStage preUserStage = UserManager.Instance.GetUserStage(stage-1);

            StageData preStageData = StageManager.Instance.GetStageData(stage-1);

            if (preStageData.clearScore > preUserStage.score)
            {
                return;
            }

            SceneManager.LoadScene("GameScene");


        }
        

    }

    public void OnClickedLeft()
    {
        stage--;
        UpdateLobby();



    }
    public void OnClickedRight()
    {
        stage++;
        UpdateLobby();



    }


}
