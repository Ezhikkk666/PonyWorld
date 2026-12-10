using UnityEngine;

public class FlappyColumn : MonoBehaviour
{
    [SerializeField] private RectTransform _rect;

    private float _speed;
    private bool _scored;

    public RectTransform Rect => _rect;
    public bool Scored => _scored;

    public void Setup(float speed)
    {
        _speed = speed;
    }

    public void MarkScored()
    {
        _scored = true;
    }

    private void Update()
    {
        Vector2 pos = _rect.anchoredPosition;
        pos.x -= _speed * Time.deltaTime;
        _rect.anchoredPosition = pos;

        var parentRect = (RectTransform)_rect.parent;
        float despawnX = -parentRect.rect.width * 0.5f - 300f;
        if (_rect.anchoredPosition.x < despawnX)
        {
            Destroy(gameObject);
        }
    }
}
