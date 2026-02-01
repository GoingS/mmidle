using UnityEngine;
using UnityEngine.UI;

public class SpriteSheetAnimator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Sprite[] _frames;
    [SerializeField] private float _frameIntervalMs = 100f;

    private int _currentFrame;
    private float _timer;

    public Sprite[] Frames
    {
        get => _frames;
        set
        {
            _frames = value;
            _currentFrame = 0;
            _timer = 0f;
            if (_spriteRenderer != null && _frames != null && _frames.Length > 0)
            {
                _spriteRenderer.sprite = _frames[0];
            }
        }
    }

    public float FrameIntervalMs
    {
        get => _frameIntervalMs;
        set => _frameIntervalMs = value;
    }

    private void Update()
    {
        if (_frames == null || _frames.Length <= 1 || _spriteRenderer == null)
        {
            return;
        }

        _timer += Time.deltaTime * 1000f;

        if (_timer >= _frameIntervalMs)
        {
            _timer -= _frameIntervalMs;
            _currentFrame = (_currentFrame + 1) % _frames.Length;
            _spriteRenderer.sprite = _frames[_currentFrame];
        }
    }
}
