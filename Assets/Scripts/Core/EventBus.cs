using System;
using System.Collections.Generic;

public static class EventBus
{
    private static Dictionary<Type, List<Delegate>> listeners = new();

    public static void Subscribe<T>(Action<T> callback)
    {
        var type = typeof(T);
        if (!listeners.ContainsKey(type))
            listeners[type] = new List<Delegate>();
        listeners[type].Add(callback);
    }

    public static void Unsubscribe<T>(Action<T> callback)
    {
        var type = typeof(T);
        if (listeners.ContainsKey(type))
            listeners[type].Remove(callback);
    }

    public static void Raise<T>(T evt)
    {
        var type = typeof(T);
        if (!listeners.ContainsKey(type)) return;
        foreach (var listener in listeners[type])
            ((Action<T>)listener)?.Invoke(evt);
    }
}