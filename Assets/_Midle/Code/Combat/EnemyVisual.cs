using UnityEngine;
using UnityEngine.UI;

public class EnemyVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteImage;
    [SerializeField] private Image _healthBarFill;
    [SerializeField] private Image _healthBarBackground;
    [SerializeField] private SpriteSheetAnimator _spriteAnimator;

    private EnemyInstance _enemyInstance;

    public void Setup(EnemyInstance enemyInstance)
    {
        _enemyInstance = enemyInstance;

        if (_enemyInstance == null || _enemyInstance.Data == null)
        {
            return;
        }

        EnemyData data = _enemyInstance.Data;

        if (_spriteImage != null)
        {
            _spriteImage.color = data.overlayColor;
        }

        if (data.animationFrames != null && data.animationFrames.Length > 0 && _spriteAnimator != null)
        {
            _spriteAnimator.FrameIntervalMs = data.frameIntervalMs;
            _spriteAnimator.Frames = data.animationFrames;
        }
        else if (_spriteImage != null)
        {
            _spriteImage.sprite = data.icon;
        }

        UpdateHealthBar();
    }

    public void UpdateHealthBar()
    {
        //Debug.Log($"[EnemyVisual] UpdateHealthBar called, hasInstance: {_enemyInstance != null}, hasFill: {_healthBarFill != null}");
        if (_enemyInstance == null || _healthBarFill == null)
        {
            return;
        }

        float healthPercent = (float)_enemyInstance.CurrentHp / _enemyInstance.MaxHp;
        //Debug.Log($"[EnemyVisual] HP: {_enemyInstance.CurrentHp}/{_enemyInstance.MaxHp} = {healthPercent}");
        _healthBarFill.fillAmount = healthPercent;
    }

    public void OnDamageTaken()
    {
        UpdateHealthBar();
    }
}
