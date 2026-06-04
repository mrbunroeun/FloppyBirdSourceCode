using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePipe : MonoBehaviour
{   
    [SerializeField] private float _speed = 0.65f;
    [SerializeField] private float _destroyXPosition = -6f;

    private void Update()
    {
        if (GameManager.instance != null)
        {
            _speed = GameManager.instance.GetPipeSpeed();
        }
        
        transform.position += Vector3.left * _speed * Time.deltaTime;

        if (transform.position.x <= _destroyXPosition)
        {
            Destroy(gameObject);
        }
    }
}
