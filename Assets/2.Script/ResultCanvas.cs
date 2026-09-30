using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultCanvas : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text resultText;

    private static ResultCanvas instance;
    public static ResultCanvas Instance //프로퍼티
    {
        get
        {
            if(instance == null)
            {
                instance = FindFirstObjectByType<ResultCanvas>(FindObjectsInactive.Include);
            }
            return instance;

        }
    }
    
  
    public void SetResult(bool clear)
    {

        gameObject.SetActive(true);

        if (clear == true)
        {
            resultText.text = "";
        }
        else
        {
            resultText.text = "Fail";
        }

            scoreText.text = GameManager.Instance.scorePoint.ToString();


    }


    public void OnClickedLobby()
    {
        SceneManager.LoadScene("LobbyScene");
    }



}
