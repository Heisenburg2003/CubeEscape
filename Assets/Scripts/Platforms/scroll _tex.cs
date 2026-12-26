using UnityEngine;
using System.Collections.Generic;
using UnityEngine;

public class scroll_tex : MonoBehaviour {

    [SerializeField] float Scrollx = 0.5f;
    [SerializeField] float Scrolly = 0.5f;

    void Update()
    { 
         float OffsetX = Time.time * Scrollx;
         float OffsetY = Time.time * Scrolly;
         GetComponent<Renderer> ().material.mainTextureOffset = new Vector2 (OffsetX,OffsetY);

    }



}

