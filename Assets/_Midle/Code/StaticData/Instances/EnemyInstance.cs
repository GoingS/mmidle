using System;

[Serializable]
public class EnemyInstance
{
    public EnemyData Data { get; private set; }
    public int CurrentHp { get; private set; }

    public bool IsDead => CurrentHp <= 0;
    public int MaxHp => Data.maxHp;

    // public delegate void OnHPChangeDelegate(int currentHp, int maxHP, int delta);
    // public OnHPChangeDelegate OnHPChange;

    public EnemyInstance(EnemyData data)
    {
        Data = data;
        CurrentHp = data.maxHp;
    }

    public void TakeDamage(int damage)
    {
        CurrentHp -= damage;
        if (CurrentHp < 0)
        {
            CurrentHp = 0;
        }
        //OnHPChange?.Invoke(CurrentHp, MaxHp, -damage);
    }

    public void Heal(int amount)
    {
        CurrentHp += amount;
        if (CurrentHp > MaxHp)
        {
            CurrentHp = MaxHp;
        }
        //OnHPChange?.Invoke(CurrentHp, MaxHp, amount);
    }

    public void ResetHp()
    {
        CurrentHp = MaxHp;
        //OnHPChange?.Invoke(CurrentHp, MaxHp, MaxHp);
    }
}
