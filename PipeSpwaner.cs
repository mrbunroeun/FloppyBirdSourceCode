using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private float _maxTime = 1.5f;
    [SerializeField] private float _heightRange = 0.45f;
    [SerializeField] private GameObject _pipe;

    private float _timer;

    private int pipesPassed = 0;
    private int nextMilestone = 10;

    private void Start()
    {
        SpawnPipe();
    }

    private void Update()
    {
        if (_timer > _maxTime)
        {
            SpawnPipe();
            _timer = 0f;
        }

        _timer += Time.deltaTime;
    }

    private void SpawnPipe()
    {
        Vector3 spawnPos = transform.position +
                           new Vector3(0, Random.Range(-_heightRange, _heightRange));

        GameObject pipe = Instantiate(_pipe, spawnPos, Quaternion.identity);

        Destroy(pipe, 10f);
    }

    public void PipePassed()
    {
        pipesPassed++;

        if (pipesPassed >= nextMilestone)
        {
            // 50% faster
            _maxTime = Mathf.Max(_maxTime * 0.5f, 0.3f);

            nextMilestone += 10;

            Debug.Log("Pipes Passed: " + pipesPassed);
            Debug.Log("New Spawn Time: " + _maxTime);
        }
    }
}