using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGameController : MonoBehaviour
{
    public Text finalScoretxt;
    public Text highScoretxt;

    void Start()
    {
        GameData data = SaveManager.Instance.LoadData();

        // 2. Hiển thị điểm
        // XÓA HẾT CÁC DÒNG PlayerPrefs.GetInt(...)
        finalScoretxt.text = "Your Score: " + data.lastScore;
        highScoretxt.text = "High Score: " + data.highScore;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RePlay();
        }
    }

    public void RePlay()
    {
        SceneManager.LoadScene(1);
    }
    public void ReturnToMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game is quitting");
    }

}
