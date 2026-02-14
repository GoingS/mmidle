using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteImage, _baseSpriteImage;

    [Header("HP Bar")]
    [SerializeField] private SpriteRenderer _hpBarFill;
    [SerializeField] private TMP_Text _hpText;

    private Player _player;
    private DungeonSubsystem _dungeonSubsystem;

    private void Start()
    {
        _player = ServiceContainer.Instance.Resolve<Player>();
        _dungeonSubsystem = ServiceContainer.Instance.Resolve<DungeonSubsystem>();

        if (_player != null)
        {
            _player.OnHpChanged += HandleHpChanged;
        }

        if (_dungeonSubsystem != null)
        {
            _dungeonSubsystem.OnDungeonEntered += HandleDungeonEntered;
            _dungeonSubsystem.OnDungeonExited += HandleDungeonExited;
        }

        // Hidden by default
        SetHpVisible(false);
    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.OnHpChanged -= HandleHpChanged;
        }

        if (_dungeonSubsystem != null)
        {
            _dungeonSubsystem.OnDungeonEntered -= HandleDungeonEntered;
            _dungeonSubsystem.OnDungeonExited -= HandleDungeonExited;
        }
    }

    private void HandleHpChanged(int currentHp, int maxHp)
    {
        RefreshHpBar();
    }

    private void HandleDungeonEntered()
    {
        SetHpVisible(true);
        RefreshHpBar();
    }

    private void HandleDungeonExited()
    {
        SetHpVisible(false);
    }

    private void SetHpVisible(bool visible)
    {
        _baseSpriteImage.gameObject.SetActive(visible);
        _hpText.gameObject.SetActive(visible);
    }

    private void RefreshHpBar()
    {
        if (_player == null) return;

        float ratio = (_player.MaxHp > 0) ? (float)_player.CurrentHp / _player.MaxHp : 0f;

        if (_hpBarFill != null)
        {
            _hpBarFill.size = new Vector2(ratio, _hpBarFill.size.y);
        }

        if (_hpText != null)
        {
            _hpText.text = $"{_player.CurrentHp}/{_player.MaxHp}";
        }
    }
}
