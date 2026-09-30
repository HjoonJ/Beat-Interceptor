using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    private void Start()
    {
        SceneManager.LoadScene("LobbyScene");
    }
}
