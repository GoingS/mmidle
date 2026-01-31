using System;
using System.Collections.Generic;
using UnityEngine;

public class ServiceContainer
{
    private static ServiceContainer _instance;
    public static ServiceContainer Instance => _instance ??= new ServiceContainer();

    private readonly Dictionary<Type, object> _instances = new Dictionary<Type, object>();
    private readonly Dictionary<Type, Func<object>> _factories = new Dictionary<Type, Func<object>>();

    public void RegisterInstance<T>(T instance)
    {
        Type type = typeof(T);
        _instances[type] = instance;
    }

    public void RegisterFactory<T>(Func<T> factory)
    {
        Type type = typeof(T);
        _factories[type] = () => factory();
    }

    public T Resolve<T>()
    {
        Type type = typeof(T);

        if (_instances.TryGetValue(type, out object instance))
        {
            return (T)instance;
        }

        if (_factories.TryGetValue(type, out Func<object> factory))
        {
            T created = (T)factory();
            _instances[type] = created;
            return created;
        }

        Debug.LogError($"[ServiceContainer] Service of type {type.Name} not registered.");
        return default;
    }

    public bool IsRegistered<T>()
    {
        Type type = typeof(T);
        return _instances.ContainsKey(type) || _factories.ContainsKey(type);
    }

    public void Clear()
    {
        _instances.Clear();
        _factories.Clear();
    }

    public static void ResetInstance()
    {
        _instance?.Clear();
        _instance = null;
    }
}
