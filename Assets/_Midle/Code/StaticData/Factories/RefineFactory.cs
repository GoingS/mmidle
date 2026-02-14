public static class RefineFactory
{
    public static RefineInstance Create(RefineMaterialData data)
    {
        if (data == null) return null;
        return new RefineInstance(data);
    }
}
