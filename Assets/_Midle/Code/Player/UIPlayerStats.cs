using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIPlayerStats : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIItemSlot _weaponSlot;
    [SerializeField] private TMP_Text _goldText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _xpText;

    private Player _player;
    private RegionProgressionSubsystem _regionProgression;
    private DungeonSubsystem _dungeonSubsystem;

    public void Initialize(Player player, RegionProgressionSubsystem regionProgression, DungeonSubsystem dungeonSubsystem = null)
    {
        _player = player;
        _regionProgression = regionProgression;
        _dungeonSubsystem = dungeonSubsystem;

        _player.OnGoldChanged += HandleGoldChanged;
        _player.OnWeaponChanged += HandleWeaponChanged;
        _regionProgression.OnRegionUnlocked += HandleRegionUnlocked;

        if (_weaponSlot != null)
        {
            _weaponSlot.OnDropReceived += HandleDropReceived;
        }

        _player.OnGainXP += HandleXPGained;
        _player.OnGainLevel += HandleLevelGained;
        RefreshAll();
    }

    public void HandleXPGained()
    {
        _xpText.text = "XP: " + (_player._currentXP).ToString() + "/" + (_player.progressionSO.xpRequired[_player.Level].ToString());
    }

    public void HandleLevelGained()
    {
        _levelText.text = "Lv. " + (_player.Level + 1).ToString();

    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.OnGoldChanged -= HandleGoldChanged;
            _player.OnWeaponChanged -= HandleWeaponChanged;
        }

        if (_regionProgression != null)
        {
            _regionProgression.OnRegionUnlocked -= HandleRegionUnlocked;
        }

        if (_weaponSlot != null)
        {
            _weaponSlot.OnDropReceived -= HandleDropReceived;
        }

    }

    private void RefreshAll()
    {
        RefreshGold();
        RefreshLevel();
        RefreshWeapon();
    }

    private void RefreshGold()
    {
        _goldText.text = $"Gold: {_player.Gold}";
    }

    private void RefreshLevel()
    {
        _levelText.text = $"Lv: {_player.Level}";
    }

    private void RefreshWeapon()
    {
        if (_weaponSlot != null)
        {
            WeaponInstance weapon = _player.EquippedWeapon;
            if (weapon != null)
            {
                _weaponSlot.SetContent(new ItemStack(weapon));
            }
            else
            {
                _weaponSlot.SetEmpty();
            }
        }
    }



    // ============ Event Handlers ============

    private void HandleGoldChanged(int newGold)
    {
        RefreshGold();
    }

    private void HandleRegionUnlocked(RegionUnlockedEventArgs args)
    {
        RefreshLevel();
    }

    private void HandleWeaponChanged(WeaponInstance weapon)
    {
        RefreshWeapon();
        if (_weaponSlot != null)
        {
            _weaponSlot.PlayShineAnimation();
        }
    }


    private void HandleDropReceived(ItemStack stack)
    {
        if (stack == null || !stack.IsWeapon)
        {
            return;
        }

        _player.TryEquipWeapon(stack.weaponInstance);
    }
}
