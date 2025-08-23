using System;
using System.Collections.Generic;
using UnityEngine;

namespace KCGT.DependencyInjection
{
    /// <summary>
    /// Простейший DI контейнер для синглтонов. Его в этом проекте достаточно
    /// </summary>
    public static class Injector
    {
        public class Lazy<T> where T : class
        {
            private T _instance;

            public T instance => _instance ??= Inject<T>();
        }

        private static Dictionary<Type, object> _objects = new();

        public static T Bind<T>(T obj) where T : class
        {
            _objects[typeof(T)] = obj;

            return obj;
        }

        public static T Inject<T>() where T : class
        {
            if (_objects.TryGetValue(typeof(T), out var obj))
            {
                return (obj as T)!;
            }

            Debug.LogError($"Object of type {typeof(T)} is not bound.");

            return null;
        }
    }
}

