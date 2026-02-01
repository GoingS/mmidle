public static class EnemyFactory
{
    public static EnemyInstance Create(EnemyData data)
    {
        if (data == null) return null;
        return new EnemyInstance(data);
    }
}
