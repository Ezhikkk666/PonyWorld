using TMPro;
using UnityEngine;

public class FlappyGame : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject _lobbyPanel;
    [SerializeField] private GameObject _gamePanel;
    [SerializeField] private GameObject _gameOverPanel;

    [Header("Scene refs")]
    [SerializeField] private FlappyPlayer _player;
    [SerializeField] private FlappySpawner _spawner;
    [SerializeField] private RectTransform _columnRoot;
    [SerializeField] private RectTransform _floor;
    [SerializeField] private RectTransform _ceiling;

    [Header("UI")]
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _finalScoreText;
    [SerializeField] private TMP_Text _rewardText;

    [Header("Balance")]
    [SerializeField] private int _rewardDivisor = 20;

    private bool _isPlaying;
    private int _score;

    private void Update()
    {
        if (!_isPlaying) 
            return;

        CheckColumnScore();
        CheckCollision();
    }

    public void StartGame()
    {
        if (_lobbyPanel != null) _lobbyPanel.SetActive(false);
        _gamePanel.SetActive(true);
        _gameOverPanel.SetActive(false);

        _score = 0;
        UpdateScoreText();

        float centerY = 0f;
        _player.ResetToStart(new Vector2(-300f, centerY));
        _player.enabled = true;
        _spawner.StartSpawning();

        _isPlaying = true;
    }

    public void GoToLobby()
    {
        _isPlaying = false;
        _spawner.StopSpawning();
        _gamePanel.SetActive(false);
        _gameOverPanel.SetActive(false);
        if (_lobbyPanel != null) _lobbyPanel.SetActive(true);
    }

    private void OnPlayerDied()
    {
        _isPlaying = false;
        _spawner.StopSpawning();
        _player.enabled = false;

        int reward = _score / _rewardDivisor;
        if (reward > 0)
        {
            GameData.Instance.AddResource1(reward);
        }

        _finalScoreText.text = $"Score: {_score}";
        _rewardText.text = $"+{reward} Pony Coin";
        _gameOverPanel.SetActive(true);
    }

    private void UpdateScoreText()
    {
        _scoreText.text = $"Score: {_score}";
    }

    private void CheckColumnScore()
    {
        float playerX = _player.Rect.anchoredPosition.x;

        for (int i = 0; i < _columnRoot.childCount; i++)
        {
            var child = _columnRoot.GetChild(i) as RectTransform;
            if (child == null) continue;

            var column = child.GetComponent<FlappyColumn>();
            if (column == null || column.Scored) continue;

            if (child.anchoredPosition.x < playerX)
            {
                column.MarkScored();
                _score++;
                UpdateScoreText();
            }
        }
    }

    private void CheckCollision()
    {
        Rect playerRect = GetWorldRect(_player.Rect);

        if (_floor != null && playerRect.Overlaps(GetWorldRect(_floor)))
        {
            OnPlayerDied();
            return;
        }
        if (_ceiling != null && playerRect.Overlaps(GetWorldRect(_ceiling)))
        {
            OnPlayerDied();
            return;
        }

        for (int i = 0; i < _columnRoot.childCount; i++)
        {
            var child = _columnRoot.GetChild(i) as RectTransform;
            if (child == null) continue;

            // У колонны могут быть дочерние Image (верх/низ).
            for (int j = 0; j < child.childCount; j++)
            {
                var part = child.GetChild(j) as RectTransform;
                if (part == null) continue;

                if (playerRect.Overlaps(GetWorldRect(part)))
                {
                    OnPlayerDied();
                    return;
                }
            }
        }
    }

    private static Rect GetWorldRect(RectTransform rt)
    {
        var corners = new Vector3[4];
        rt.GetWorldCorners(corners);
        return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
    }
}
