using System;
using System.Collections.Generic;
using UnityEngine;

public static class ScriptableObjectUtils
{
    private const string DATA_PATH = "";

    private static readonly Dictionary<Type, ScriptableObject[]> _cache = new Dictionary<Type, ScriptableObject[]>();

    // === GENERIC METHODS ===

    public static T[] GetAll<T>() where T : ScriptableObject
    {
        Type type = typeof(T);

        if (_cache.TryGetValue(type, out ScriptableObject[] cached))
        {
            return cached as T[];
        }

        T[] loaded = Resources.LoadAll<T>(DATA_PATH);
        _cache[type] = loaded;
        return loaded;
    }

    public static T Get<T>() where T : ScriptableObject
    {
        T[] all = GetAll<T>();
        if (all != null && all.Length > 0)
        {
            return all[0];
        }
        return null;
    }

    public static T Get<T>(string name) where T : ScriptableObject
    {
        T[] all = GetAll<T>();
        if (all == null) return null;
        foreach (T item in all)
        {
            if (item.name == name) return item;
        }
        return null;
    }

    public static T Get<T>(Predicate<T> predicate) where T : ScriptableObject
    {
        T[] all = GetAll<T>();
        if (all == null) return null;
        foreach (T item in all)
        {
            if (predicate(item)) return item;
        }
        return null;
    }

    public static void ClearCache()
    {
        _cache.Clear();
    }

    public static void ClearCache<T>() where T : ScriptableObject
    {
        _cache.Remove(typeof(T));
    }
}
