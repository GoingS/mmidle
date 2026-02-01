public static class GemFactory
{
    public static GemInstance Create(GemData data)
    {
        if (data == null) return null;
        return new GemInstance(data);
    }
}
