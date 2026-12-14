using System;
using UnityEngine;

public class Factory<T> : IFactory<T> where T : Component
{
    private readonly T _prefab;
    private readonly Action<T> _onCreated;

    public Factory(T prefab, Action<T> onCreated = null)
    {
        _prefab = prefab;
        _onCreated = onCreated;
    }

    public T Create()
    {
        var instance = UnityEngine.Object.Instantiate(_prefab);
        _onCreated?.Invoke(instance);
        return instance;
    }

    public T Create(Vector3 position, Quaternion rotation)
    {
        var instance = UnityEngine.Object.Instantiate(_prefab, position, rotation);
        _onCreated?.Invoke(instance);
        return instance;
    }
}