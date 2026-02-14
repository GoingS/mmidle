using System;
using System.Collections.Generic;
using UnityEngine;

public class CombatSubsystem
{
    private Player _player;
    private DropSubsystem _dropSubsystem;
    private DungeonSubsystem _dungeonSubsystem;

    private Encounter _currentEncounter;
    private float _attackCooldown;

    public Encounter CurrentEncounter => _currentEncounter;
    public bool IsInCombat => _currentEncounter != null && _currentEncounter.IsActive;
    public float AttackCooldown => _attackCooldown;

    public event Action<Encounter> OnEncounterStarted;
    public event Action<Encounter> OnEncounterEnded;
    public event Action<float> OnPlayerAttack;
    public event Action<float> OnPlayerDamaged;
    public event Action<EnemyInstance, List<DropResult>> OnEnemyDefeated;

    public void Initialize(Player player, DropSubsystem dropSubsystem, DungeonSubsystem dungeonSubsystem = null)
    {
        _player = player;
        _dropSubsystem = dropSubsystem;
        _dungeonSubsystem = dungeonSubsystem;
    }

    public void StartEncounter()
    {
        if (_currentEncounter != null && _currentEncounter.IsActive)
        {
            EndEncounter();
        }

        bool isDungeon = _dungeonSubsystem != null && _dungeonSubsystem.IsInDungeon;
        _currentEncounter = new Encounter(enableEnemyAttacks: isDungeon);
        _currentEncounter.OnEnemyDefeated += HandleEnemyDefeated;
        _currentEncounter.OnPlayerDamaged += HandlePlayerDamaged;

        _attackCooldown = 0f;

        OnEncounterStarted?.Invoke(_currentEncounter);
    }

    public void EndEncounter()
    {
        if (_currentEncounter == null)
        {
            return;
        }

        _currentEncounter.OnEnemyDefeated -= HandleEnemyDefeated;
        _currentEncounter.OnPlayerDamaged -= HandlePlayerDamaged;

        Encounter endedEncounter = _currentEncounter;
        _currentEncounter = null;

        OnEncounterEnded?.Invoke(endedEncounter);
    }

    public void SpawnEnemy(EnemyData enemyData)
    {
        if (_currentEncounter == null || !_currentEncounter.IsActive)
        {
            StartEncounter();
        }

        _currentEncounter.SpawnEnemy(enemyData);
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

        // Weapon weakness system: double damage if weapon type matches enemy weakness
        if (weapon.Data != null && enemy.Data.weakness != WeaponType.None && weapon.Data.weaponType == enemy.Data.weakness)
        {
            baseDamage *= 2f;
        }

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

        List<DropResult> drops = ProcessEnemyDrop(enemy);

        OnEnemyDefeated?.Invoke(enemy, drops);
    }

    private void HandlePlayerDamaged(float damage)
    {
        int intDamage = Mathf.RoundToInt(damage);
        _player?.TakeDamage(intDamage);

        OnPlayerDamaged?.Invoke(damage);
    }

    private List<DropResult> ProcessEnemyDrop(EnemyInstance enemy)
    {
        if (enemy.Data.DropTable == null || !enemy.Data.DropTable.HasEntries)
        {
            return new List<DropResult>();
        }

        return _dropSubsystem?.ProcessDropTable(enemy.Data.DropTable) ?? new List<DropResult>();
    }
}
