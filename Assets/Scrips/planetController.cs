using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class planetController : MonoBehaviour
{
    public float speed = 3f;
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);
    }
    void OnBecameInvisible()
    {
        Destroy(this.gameObject);
    }
}
