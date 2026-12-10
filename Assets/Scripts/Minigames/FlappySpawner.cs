using UnityEngine;

public class FlappySpawner : MonoBehaviour
{
    [SerializeField] private FlappyColumn _columnPrefab;
    [SerializeField] private RectTransform _parent;
    [SerializeField] private float _spawnInterval = 2f;
    [SerializeField] private float _columnSpeed = 400f;
    [SerializeField] private float _gapSize = 300f;
    [SerializeField] private float _minGapY = 300f;
    [SerializeField] private float _maxGapY = 1200f;
    [SerializeField] private float _spawnMargin = 300f;

    private float _timer;
    private bool _isSpawning;

    public void StartSpawning()
    {
        ClearAll();
        _timer = 0f;
        _isSpawning = true;
    }

    public void StopSpawning()
    {
        _isSpawning = false;
    }

    private void Update()
    {
        if (!_isSpawning) return;

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            SpawnOne();
            _timer = _spawnInterval;
        }
    }

    private void SpawnOne()
    {
        var column = Instantiate(_columnPrefab, _parent);
        float gapCenterY = Random.Range(_minGapY, _maxGapY);
        float spawnX = _parent.rect.width * 0.5f + _spawnMargin;

        column.Setup(_columnSpeed, gapCenterY, _gapSize);
        column.Rect.anchoredPosition = new Vector2(spawnX, 0);
    }

    private void ClearAll()
    {
        for (int i = _parent.childCount - 1; i >= 0; i--)
        {
            Destroy(_parent.GetChild(i).gameObject);
        }
    }
}
