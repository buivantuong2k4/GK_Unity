using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource oneShotSoure;
    public AudioSource hitSoure;
    public AudioSource starSoure;

    public AudioClip oneshotClip;
    public AudioClip hitClip;
    public AudioClip starClip;
    // Start is called before the first frame update
    void Start()
    {

    }

    public void Playoneshot()
    {
        oneShotSoure.clip = oneshotClip;
        oneShotSoure.PlayOneShot(oneshotClip);
    }
    public void PlayHit()
    {
        hitSoure.clip = hitClip;
        hitSoure.PlayOneShot(hitClip);
    }
    public void PlayStar()
    {
        starSoure.clip = starClip;
        starSoure.PlayOneShot(starClip);
    }
}
