using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePipe : MonoBehaviour
{   
    [SerializeField] private float _startSpeed = 0.65f;
    [SerializeField] private float _speedIncreaseInterval = 5f;
    [SerializeField] private float _speedIncreasePercentage = 0.1f;
    [SerializeField] private float _maxSpeed = 5f;
    [SerializeField] private float _destroyXPosition = -10f;

    private static float currentSpeed;
    private static float speedTimer;
    private static int lastUpdatedFrame;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetPipeSpeed()
    {
        currentSpeed = 0f;
        speedTimer = 0f;
        lastUpdatedFrame = 0;
    }

    private void Awake()
    {
        if (currentSpeed <= 0f)
        {
            currentSpeed = _startSpeed;
        }
    }

    private void Update()
    {
        if (lastUpdatedFrame != Time.frameCount)
        {
            speedTimer += Time.deltaTime;

            if (speedTimer >= _speedIncreaseInterval)
            {
                currentSpeed = Mathf.Min(currentSpeed * (1f + _speedIncreasePercentage), _maxSpeed);
                speedTimer = 0f;
                Debug.Log("Pipe move speed: " + currentSpeed);
            }

            lastUpdatedFrame = Time.frameCount;
        }
        
        transform.position += Vector3.left * currentSpeed * Time.deltaTime;

        if (transform.position.x <= _destroyXPosition)
        {
            Destroy(gameObject);
        }
    }
}
