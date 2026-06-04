using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePipe : MonoBehaviour
{   
    [SerializeField] private float _speed = 0.65f;
    [SerializeField] private float _speedIncreaseInterval = 3f;
    [SerializeField] private float _speedIncreasePercentage = 0.1f;

    private float _timer = 0f;

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _speedIncreaseInterval)
        {
            _speed *= (1f + _speedIncreasePercentage);
            _timer = 0f;
        }
        
        transform.position += Vector3.left * _speed * Time.deltaTime;
    }
}