using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ParallaxBackground : MonoBehaviour
{
    private GameObject cam;

    [SerializeField] private float parallaxEffect;

    private float xPosition;

    private float length;

    void Start()
    {
        length=GetComponent<SpriteRenderer>().bounds.size.x;

        cam = GameObject.Find("Main Camera");

        xPosition=transform.position.x;
    }

   
    void Update()
    {
        float DistanceMoved = cam.transform.position.x*(1-parallaxEffect);
        if(DistanceMoved > xPosition+length)
            xPosition = xPosition + length;
        else if(DistanceMoved < xPosition - length)
           xPosition = xPosition - length;

        float distanceToMove = cam.transform.position.x * parallaxEffect;

        transform.position = new Vector3(xPosition + distanceToMove, transform.position.y);


    }
}
