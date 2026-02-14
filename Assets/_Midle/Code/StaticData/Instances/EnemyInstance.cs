using System;

[Serializable]
public class EnemyInstance
{
    public EnemyData Data { get; private set; }
    public int CurrentHp { get; private set; }

    public bool IsDead => CurrentHp <= 0;
    public int MaxHp => Data.maxHp;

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
    }

    public void Heal(int amount)
    {
        CurrentHp += amount;
        if (CurrentHp > MaxHp)
        {
            CurrentHp = MaxHp;
        }
    }

    public void ResetHp()
    {
        CurrentHp = MaxHp;
    }
}
