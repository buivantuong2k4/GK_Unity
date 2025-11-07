using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject[] enemyPrefab;
    public GameObject starPrefab;
    public GameObject[] planetPrefab;
    public GameObject playerprefab;
    public float minInstaniateValue;
    public float maxInstaniateValue;
    public float enemyDestroyTime = 5f;
    [Header("Particle Effects")]
    public GameObject explosion;
    public GameObject MuzzierFlash;

    [Header("Panels")]
    public GameObject startMenu;
    public GameObject pauseMenu;

    [Header("Bullet")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    public int score;
    public Text txtScore;
    public Text txtScoreFinal;

    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {

        pauseMenu.SetActive(false);
        InstantiatePlayer();
        InvokeRepeating("InstantiateEnemy", 1f, 1f);
        InvokeRepeating("InstantiateStar", 2f, 3f);
        InvokeRepeating("InstantiatePlanet", 2f, 10f);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseGame(true);
        }
    }
    void InstantiateEnemy()
    {

        int randomIndex = Random.Range(0, enemyPrefab.Length);

        // 2. Tạo vị trí xuất hiện ngẫu nhiên theo trục X, Y cố định ở trên cùng màn hình
        Vector3 enemyPos = new Vector3(Random.Range(minInstaniateValue, maxInstaniateValue), 6f, 0f);

        GameObject enemy = Instantiate(enemyPrefab[randomIndex], enemyPos, Quaternion.identity);
    }
    void InstantiateStar()
    {
        Vector3 starPos = new Vector3(Random.Range(minInstaniateValue, maxInstaniateValue), 6f, 0f);

        GameObject star = Instantiate(starPrefab, starPos, Quaternion.identity);
    }
    void InstantiatePlanet()
    {
        int randomIndex = Random.Range(0, planetPrefab.Length);
        Vector3 planetPos = new Vector3(Random.Range(minInstaniateValue, maxInstaniateValue), 6f, 0f);

        GameObject planet = Instantiate(planetPrefab[randomIndex], planetPos, Quaternion.identity);
    }

    public void InstantiatePlayer()
    {

        Vector3 playerpos = new Vector3(0f, -3f, 0f);
        GameObject enemy = Instantiate(playerprefab, playerpos, Quaternion.Euler(0f, 0f, 0f));

        Time.timeScale = 1f;
    }

    public void PauseGame(bool isPaused)
    {
        if (isPaused == true)
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 1f;
        }
    }
    public void ReturnMenu()
    {
        SceneManager.LoadScene(0);
    }
    public void ResetScore()
    {
        score = 0;
        txtScore.text = "Score: " + score;
    }
    public void SetScore(int value)
    {
        score = value;
    }
    public int GetScore()
    {
        return score;
    }
    public void IncrementScore()
    {
        score += 10;
        txtScore.text = "Score: " + score;
    }
    // void DestroyAllWithtag(string tag)
    // {
    //     GameObject[] prefabs = GameObject.FindGameObjectsWithTag(tag);
    //     foreach (GameObject prefab in prefabs)
    //     {
    //         Destroy(prefab);
    //     }
    // }
    // public void InstantiateParticles(GameObject gm, Transform trans)
    // {
    //     Instantiate(gm, trans.position, trans.rotation);
    //     Destroy(gm, 2f);
    // }

}
