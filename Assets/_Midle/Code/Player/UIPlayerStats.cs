using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIPlayerStats : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIItemSlot _weaponSlot;
    [SerializeField] private TMP_Text _goldText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private Image _expBarFill;

    private Player _player;

    public void Initialize(Player player)
    {
        _player = player;

        _player.OnGoldChanged += HandleGoldChanged;
        _player.OnLevelUp += HandleLevelUp;
        _player.OnXpGained += HandleXpGained;
        _player.OnWeaponChanged += HandleWeaponChanged;

        RefreshAll();
    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.OnGoldChanged -= HandleGoldChanged;
            _player.OnLevelUp -= HandleLevelUp;
            _player.OnXpGained -= HandleXpGained;
            _player.OnWeaponChanged -= HandleWeaponChanged;
        }
    }

    private void RefreshAll()
    {
        RefreshGold();
        RefreshLevel();
        RefreshExpBar();
        RefreshWeapon();
    }

    private void RefreshGold()
    {
        _goldText.text = _player.Gold.ToString("N0");
    }

    private void RefreshLevel()
    {
        _levelText.text = $"Lv. {_player.Level}";
    }

    private void RefreshExpBar()
    {
        if (_expBarFill == null)
        {
            return;
        }

        int currentXp = _player.CurrentXp;
        int xpForNextLevel = _player.GetXpForNextLevel();
        float fillAmount = (float)currentXp / xpForNextLevel;
        _expBarFill.fillAmount = fillAmount;
    }

    private void RefreshWeapon()
    {
        _weaponSlot.SetWeapon(_player.EquippedWeapon);
    }

    private void HandleGoldChanged(int newGold)
    {
        RefreshGold();
    }

    private void HandleLevelUp(int newLevel)
    {
        RefreshLevel();
        RefreshExpBar();
    }

    private void HandleXpGained(int amount)
    {
        RefreshExpBar();
    }

    private void HandleWeaponChanged(WeaponInstance weapon)
    {
        RefreshWeapon();
        _weaponSlot.PlayShineAnimation();
    }
}
