using UnityEngine;

public class DinoSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private DinoObstacle _obstaclePrefab;

    [Header("Parent")]
    [SerializeField] private RectTransform _spawnParent;

    [Header("Balance")]
    [SerializeField] private float _minInterval = 1.2f;
    [SerializeField] private float _maxInterval = 2.5f;
    [SerializeField] private float _obstacleSpeed = 500f;
    [SerializeField] private float _spawnMargin = 100f;
    [SerializeField] private float _groundY = 40f;
    [SerializeField] private float _flyingHeight = 250f;
    [SerializeField] private float _flyingChance = 0.3f;
    [SerializeField] private float _minDistance = 400f;

    private float _timer;
    private bool _isSpawning;
    private float _lastSpawnX;

    public void StartSpawning()
    {
        ClearAll();
        _timer = Random.Range(_minInterval, _maxInterval);
        _lastSpawnX = 0f;
        _isSpawning = true;
    }

    public void StopSpawning()
    {
        _isSpawning = false;
    }

    private void Update()
    {
        if (!_isSpawning)
            return;

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            SpawnOne();
            _timer = Random.Range(_minInterval, _maxInterval);
        }
    }

    private void SpawnOne()
    {
        bool isFlying = Random.value < _flyingChance;
        float y = isFlying ? _groundY + _flyingHeight : _groundY;

        var obstacle = Instantiate(_obstaclePrefab, _spawnParent);
        obstacle.Setup(_obstacleSpeed, isFlying);

        float spawnX = _spawnParent.rect.width * 0.5f + _spawnMargin;
        obstacle.Rect.anchoredPosition = new Vector2(spawnX, y);

        if (_lastSpawnX != 0)
        {
            float distance = spawnX - _lastSpawnX;
            if (distance < _minDistance)
            {
                _timer = 0.1f;
                return;
            }
        }
    }

    private void ClearAll()
    {
        for (int i = _spawnParent.childCount - 1; i >= 0; i--)
        {
            Destroy(_spawnParent.GetChild(i).gameObject);
        }
    }
}
