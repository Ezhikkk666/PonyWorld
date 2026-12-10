using UnityEngine;

public class FlappyPlayer : MonoBehaviour
{
    [SerializeField] private RectTransform _rect;
    [SerializeField] private float _gravity = 1500f;
    [SerializeField] private float _jumpForce = 500f;

    private float _velocityY;

    public RectTransform Rect => _rect;

    private void Update()
    {
        _velocityY -= _gravity * Time.deltaTime;
        _rect.anchoredPosition += new Vector2(0, _velocityY * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space)) Jump();
    }

    public void Jump()
    {
        _velocityY = _jumpForce;
    }

    public void ResetToStart(Vector2 startPos)
    {
        _rect.anchoredPosition = startPos;
        _velocityY = 0f;
    }
}
