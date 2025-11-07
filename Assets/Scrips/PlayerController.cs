using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float minxPos = -2.5f;
    public float maxxPos = 2.5f;
    public float minyPos = -4.5f;
    public float maxyPos = 4.5f;
    [Header("Missile")]
    public float speed = 10f;
    public GameObject missile;
    public Transform missileSpawnPosition;
    public float destroyTime = 1f;

    public Transform muzzleSpawnPosition;
    private AudioManager audioManager;

    void Awake()
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }
    private void Update()
    {
        PlayrMovement();
        PlayerShoot();
    }
    void PlayrMovement()
    {
        float xPos = Input.GetAxis("Horizontal");
        float yPos = Input.GetAxis("Vertical");
        if ((transform.position.x <= minxPos && xPos < 0) || (transform.position.x >= maxxPos && xPos > 0))
        {
            return;
        }
        if ((transform.position.y <= minyPos && yPos < 0) || (transform.position.y >= maxyPos && yPos > 0))
        {
            return;
        }
        Vector3 movement = new Vector3(xPos, yPos, 0) * speed * Time.deltaTime;
        transform.Translate(movement);
    }
    void PlayerShoot()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            audioManager.Playoneshot();
            SpawnMissile();
            SpawnMuzzleFlash();
        }
    }
    void SpawnMissile()
    {
        GameObject gm = Instantiate(missile, missileSpawnPosition);
        gm.transform.SetParent(null);

    }
    void SpawnMuzzleFlash()
    {
        GameObject muzzle = Instantiate(GameManager.instance.MuzzierFlash, muzzleSpawnPosition);
        muzzle.transform.SetParent(null);
        Destroy(muzzle, destroyTime);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            GameObject gm = Instantiate(GameManager.instance.explosion, this.transform.position, this.transform.rotation);
            Destroy(gm, destroyTime);
            Destroy(this.gameObject);
            Destroy(collision.gameObject);
            EndGame();

        }
        if (collision.gameObject.tag == "star")
        {
            GameManager.instance.IncrementScore();
            audioManager.PlayStar();
            Debug.Log("Collide with star");
            GameObject gm = Instantiate(GameManager.instance.explosion, this.transform.position, this.transform.rotation);
            Destroy(gm, destroyTime);

            Destroy(collision.gameObject);


        }
    }
    public void EndGame()
    {

        GameData data = SaveManager.Instance.LoadData();
        int score = GameManager.instance.GetScore();
        data.lastScore = score; // Lưu điểm của lần chơi này

        if (score > data.highScore)
        {
            data.highScore = score; // Cập nhật điểm cao nhất
        }

        SaveManager.Instance.SaveData(data);
        SceneManager.LoadScene(2);
    }


}
