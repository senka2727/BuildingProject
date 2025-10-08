using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorVisualBuilding : MonoBehaviour
{
    private int CurrentObstaclesCount;
    private SpriteRenderer MyRenderer; 

    void Start(){
        MyRenderer = GetComponent<SpriteRenderer>();
    }

    void Update(){
        MyRenderer.color = canPlaceMe() ? Color.green : Color.red;
    }

    void OnTriggerEnter2D(Collider2D other){
        if(other.CompareTag("Obstacle")) CurrentObstaclesCount += 1;
    }

    void OnTriggerExit2D(Collider2D other){
        if(other.CompareTag("Obstacle")) CurrentObstaclesCount -= 1;
    }

    public bool canPlaceMe(){
        return CurrentObstaclesCount == 0;
    }
}
