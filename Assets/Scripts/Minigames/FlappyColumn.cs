using UnityEngine;

public class FlappyColumn : MonoBehaviour
{
    [SerializeField] private RectTransform _rect;
    [SerializeField] private RectTransform _topColumn;
    [SerializeField] private RectTransform _bottomColumn;

    private float _speed;
    private bool _scored;

    public RectTransform Rect => _rect;
    public bool Scored => _scored;

    public void Setup(float speed, float gapCenterY, float gapSize)
    {
        _speed = speed;

        float halfGap = gapSize * 0.5f;
        float totalHeight = ((RectTransform)transform).rect.height;

        _topColumn.anchorMin = new Vector2(0, 0.5f);
        _topColumn.anchorMax = new Vector2(1, 0.5f);
        _topColumn.pivot = new Vector2(0.5f, 0f);
        _topColumn.anchoredPosition = new Vector2(0, gapCenterY + halfGap);
        _topColumn.sizeDelta = new Vector2(0, totalHeight * 0.5f - (gapCenterY + halfGap));

        _bottomColumn.anchorMin = new Vector2(0, 0.5f);
        _bottomColumn.anchorMax = new Vector2(1, 0.5f);
        _bottomColumn.pivot = new Vector2(0.5f, 1f);
        _bottomColumn.anchoredPosition = new Vector2(0, gapCenterY - halfGap);
        _bottomColumn.sizeDelta = new Vector2(0, (gapCenterY - halfGap) - (-totalHeight * 0.5f));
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
