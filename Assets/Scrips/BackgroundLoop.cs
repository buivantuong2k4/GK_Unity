using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundLoop : MonoBehaviour
{
    public float speed = 0.1f;
    private MeshRenderer meshRenderer;
    private float y_Scroll;
    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        Scroll();
    }
    void Scroll()
    {
        y_Scroll = Time.time * speed;
        Vector2 offset = new Vector2(0f, y_Scroll);
        meshRenderer.sharedMaterial.SetTextureOffset("_MainTex", offset);
    }

}
