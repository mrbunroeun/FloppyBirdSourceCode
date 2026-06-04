using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private GameObject _gameOverCanvas;
    [SerializeField] private float _baseSpeed = 0.65f;
    [SerializeField] private float _speedIncreaseInterval = 5f;
    [SerializeField] private float _speedIncreasePercentage = 0.1f;
    [SerializeField] private float _maxSpeed = 5f;

    private float _currentSpeed;
    private float _timer = 0f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Time.timeScale = 1f;
        _maxSpeed = Mathf.Max(_maxSpeed, _baseSpeed);
        _currentSpeed = _baseSpeed;
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= _speedIncreaseInterval)
        {
            IncreasePipeSpeed();
            _timer = 0f;
        }
    }

    public float GetPipeSpeed()
    {
        return _currentSpeed;
    }

    public void IncreasePipeSpeed()
    {
        if (_currentSpeed >= _maxSpeed)
        {
            return;
        }

        float previousSpeed = _currentSpeed;
        _currentSpeed = Mathf.Min(_currentSpeed * (1f + _speedIncreasePercentage), _maxSpeed);
        Debug.Log("Pipe speed increased from " + previousSpeed + " to " + _currentSpeed);
    }

    public void GameOver()
    {
        _gameOverCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
