using UnityEngine;

public class DinoObstacle : MonoBehaviour
{
    [SerializeField] private RectTransform _rect;
    [SerializeField] private float _despawnMargin = 200f;

    private float _speed;
    private bool _isFlying;

    public RectTransform Rect => _rect;
    public bool IsFlying => _isFlying;

    public void Setup(float speed, bool isFlying)
    {
        _speed = speed;
        _isFlying = isFlying;
    }

    private void Update()
    {
        Vector2 pos = _rect.anchoredPosition;
        pos.x -= _speed * Time.deltaTime;
        _rect.anchoredPosition = pos;

        var parentRect = (RectTransform)_rect.parent;
        float despawnX = -parentRect.rect.width * 0.5f - _despawnMargin;
        if (_rect.anchoredPosition.x < despawnX)
        {
            Destroy(gameObject);
        }
    }
}
