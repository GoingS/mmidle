using System;
using UnityEngine;

public class CombatSubsystem
{
    private Player _player;
    private DropSubsystem _dropSubsystem;
    private RegionProgressionSubsystem _regionProgression;

    private Encounter _currentEncounter;
    private float _attackCooldown;

    public Encounter CurrentEncounter => _currentEncounter;
    public bool IsInCombat => _currentEncounter != null && _currentEncounter.IsActive;
    public float AttackCooldown => _attackCooldown;

    public event Action<Encounter> OnEncounterStarted;
    public event Action<Encounter> OnEncounterEnded;
    public event Action<float> OnPlayerAttack;
    public event Action<EnemyInstance> OnEnemyDefeated;

    public void Initialize(Player player, DropSubsystem dropSubsystem, RegionProgressionSubsystem regionProgression)
    {
        _player = player;
        _dropSubsystem = dropSubsystem;
        _regionProgression = regionProgression;

        Debug.Log("[CombatSubsystem] Initialized");
    }

    public void StartEncounter(RegionData region, bool isBoss = false)
    {
        if (region == null)
        {
            Debug.LogWarning("[CombatSubsystem] Cannot start encounter - no region specified.");
            return;
        }

        if (_currentEncounter != null && _currentEncounter.IsActive)
        {
            EndEncounter();
        }

        _currentEncounter = new Encounter(region, isBoss);
        _currentEncounter.OnEnemyDefeated += HandleEnemyDefeated;
        _currentEncounter.OnWaveComplete += HandleWaveComplete;
        _currentEncounter.OnBossEncounterEnd += HandleBossEncounterEnd;

        OnEncounterStarted?.Invoke(_currentEncounter);

        _currentEncounter.SpawnNextEnemy();
        _attackCooldown = 0f;

        Debug.Log($"[CombatSubsystem] Started {(isBoss ? "boss " : "")}encounter in region: {region.regionName}");
    }

    public void EndEncounter()
    {
        if (_currentEncounter == null)
        {
            return;
        }

        _currentEncounter.OnEnemyDefeated -= HandleEnemyDefeated;
        _currentEncounter.OnWaveComplete -= HandleWaveComplete;
        _currentEncounter.OnBossEncounterEnd -= HandleBossEncounterEnd;

        Encounter endedEncounter = _currentEncounter;
        _currentEncounter = null;

        OnEncounterEnded?.Invoke(endedEncounter);

        Debug.Log("[CombatSubsystem] Encounter ended");
    }

    public void Update(float deltaTime)
    {
        if (!IsInCombat)
        {
            return;
        }

        _currentEncounter.Update(deltaTime);

        if (!_currentEncounter.IsActive)
        {
            return;
        }

        if (_attackCooldown > 0f)
        {
            _attackCooldown -= deltaTime;
        }

        if (_attackCooldown <= 0f && _currentEncounter.CurrentEnemy != null)
        {
            PerformAttack();
        }
    }

    private void PerformAttack()
    {
        if (_currentEncounter?.CurrentEnemy == null)
        {
            return;
        }

        WeaponInstance weapon = _player?.EquippedWeapon;
        if (weapon == null)
        {
            Debug.LogWarning("[CombatSubsystem] Player has no weapon equipped - cannot attack.");
            _attackCooldown = 1f;
            return;
        }

        float damage = CalculateDamage(weapon, _currentEncounter.CurrentEnemy);
        _currentEncounter.DealDamageToCurrentEnemy(damage);

        float attackSpeed = weapon.AttackSpeed;
        float attackSpeedBonus = weapon.GetTotalModifierValue(ModifierType.AttackSpeed);
        float effectiveAttackSpeed = attackSpeed * (1f + attackSpeedBonus / 100f);
        _attackCooldown = 1f / Mathf.Max(0.1f, effectiveAttackSpeed);

        OnPlayerAttack?.Invoke(damage);
    }

    private float CalculateDamage(WeaponInstance weapon, EnemyInstance enemy)
    {
        float baseDamage = weapon.Damage;

        float flatDamage = weapon.GetTotalModifierValue(ModifierType.FlatDamage);
        baseDamage += flatDamage;

        float percentBonus = weapon.GetTotalModifierValue(ModifierType.PercentDamage);
        baseDamage *= (1f + percentBonus / 100f);

        ModifierType enemyTypeModifier = GetModifierForEnemyType(enemy.Data.enemyType);
        float typeBonus = weapon.GetTotalModifierValue(enemyTypeModifier);
        baseDamage *= (1f + typeBonus / 100f);

        float critChance = weapon.GetTotalModifierValue(ModifierType.CritChance);
        if (UnityEngine.Random.value * 100f < critChance)
        {
            float critDamage = 150f + weapon.GetTotalModifierValue(ModifierType.CritDamage);
            baseDamage *= critDamage / 100f;
        }

        return baseDamage;
    }

    private ModifierType GetModifierForEnemyType(EnemyType enemyType)
    {
        switch (enemyType)
        {
            case EnemyType.Undead:
                return ModifierType.DamageVsUndead;
            case EnemyType.Demon:
                return ModifierType.DamageVsDemon;
            case EnemyType.Beast:
                return ModifierType.DamageVsBeast;
            case EnemyType.Plant:
                return ModifierType.DamageVsPlant;
            case EnemyType.Insect:
                return ModifierType.DamageVsInsect;
            case EnemyType.Dragon:
                return ModifierType.DamageVsDragon;
            case EnemyType.Boss:
                return ModifierType.DamageVsBoss;
            default:
                return ModifierType.FlatDamage;
        }
    }

    private void HandleEnemyDefeated(EnemyInstance enemy)
    {
        if (enemy == null)
        {
            return;
        }

        int xpReward = enemy.Data.xpReward;
        _player?.GainXp(xpReward);
        Debug.Log($"[CombatSubsystem] Player gained {xpReward} XP");

        ProcessEnemyDrop(enemy);

        OnEnemyDefeated?.Invoke(enemy);

        if (_currentEncounter != null && _currentEncounter.IsActive && !_currentEncounter.IsWaveComplete && !_currentEncounter.IsBossEncounter)
        {
            _currentEncounter.SpawnNextEnemy();
        }
    }

    private void ProcessEnemyDrop(EnemyInstance enemy)
    {
        if (enemy.Data.dropTable == null)
        {
            return;
        }

        var drops = _dropSubsystem?.ProcessDropTable(enemy.Data.dropTable);
        if (drops == null)
        {
            return;
        }

        foreach (DropResult drop in drops)
        {
            if (drop.Type == DropType.Weapon && drop.Item is WeaponInstance weaponInstance)
            {
                _player?.AddWeapon(weaponInstance);
            }
            else if (drop.Type == DropType.Gold)
            {
                _player?.AddGold(drop.Amount);
            }
        }
    }

    private void HandleWaveComplete()
    {
        Debug.Log("[CombatSubsystem] Wave complete - progressing to next wave");
        _regionProgression?.ProgressWave();
    }

    private void HandleBossEncounterEnd(bool victory)
    {
        if (victory)
        {
            Debug.Log("[CombatSubsystem] Boss defeated!");
            _regionProgression?.OnBossDefeated();
        }
        else
        {
            Debug.Log("[CombatSubsystem] Boss encounter failed - restarting encounter");
        }

        EndEncounter();

        if (_regionProgression?.CurrentRegion != null)
        {
            bool startBoss = !victory && _regionProgression.CurrentWave >= _regionProgression.CurrentRegion.wavesBeforeBoss;
            StartEncounter(_regionProgression.CurrentRegion, startBoss);
        }
    }
}
