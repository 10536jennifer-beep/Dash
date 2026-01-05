using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundMaker : MonoBehaviour
{
    public GameObject[] prefabs;
    public float offsetMin = -1.5f;
    public float offsetMax = 1f;
    int groundCount = 0;
    public float maxJumpableDistance = 2f;
   
   // Start is called before the first frame update
   /* void Start()
    {
        InvokeRepeating("MakeGrounds", 1f, 1f);
    }*/
    public float _startWaitingTime = 1;
    public float _interval = 2;


    private float _currentInterval;
    private float _time;

    private bool _isStart;
    float speed = 1;
    float GroundSpeed = 1.2f;
    float speedFactor = 1.2f;
    //public float makeGroundSpeed = 1.2;

    private void Start()
    {
        speed = 1;
        _isStart = true;
        _currentInterval = _startWaitingTime;
    }


    private void Update()
    {
        _time += Time.deltaTime;


        if (_time >= _currentInterval)
        {
            _time = 0;
            MakeGrounds();

            if (_isStart)
            {
                _isStart = false;
                _currentInterval = _interval / speed;
            }
        }
    }

    void MakeGrounds()
    {
        

        int number = Random.Range(0, 4);

        float offset = Random.Range(offsetMin, offsetMax);
        offset = Mathf.Clamp(offset, offsetMin, offsetMax);
       
        Instantiate(prefabs[number], 
        transform.position + new Vector3(offset, 0 ,0), 
        transform.rotation);

        groundCount  ++;
        Debug.Log("Grounds made: " + groundCount);
        if (groundCount % 10 == 0)
        {
            Debug.Log("Speed up!");
            speed *= GroundSpeed * speedFactor;
            GroundMove.speed *= GroundSpeed;
        }
    }
} 
