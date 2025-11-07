using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileController : MonoBehaviour
{
    public float missileSpeed = 25f;
    private AudioManager audioManager;

    void Awake()
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * missileSpeed * Time.deltaTime);
    }
    void OnBecameInvisible()
    {
        Destroy(this.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            audioManager.PlayHit();
            GameObject gm = Instantiate(GameManager.instance.explosion, this.transform.position, this.transform.rotation);
            Destroy(gm, 1f);
            Destroy(this.gameObject);
            Destroy(collision.gameObject);
        }
    }
}
