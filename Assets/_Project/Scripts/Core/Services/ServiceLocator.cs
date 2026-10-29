using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoGame.Core.Services
{
    /// <summary>
    /// Registry of global services (scene loading, audio, save), keyed by interface type.
    /// Services are registered by the Bootstrapper in the Boot scene; callers look them up once
    /// (Awake / Start / OnEnable) and cache the result, never every frame.
    /// Used instead of singletons: callers depend on an interface, and tests can register fakes.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        // Domain reload is disabled (Enter Play Mode Options), so static state survives between
        // Play sessions. Clear it before any scene loads.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Services.Clear();
        }

        /// <summary>Registers <paramref name="service"/> as the implementation of T, replacing any previous one.</summary>
        public static void Register<T>(T service) where T : class
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            Services[typeof(T)] = service;
        }

        /// <summary>
        /// Removes T only if <paramref name="service"/> is the registered instance,
        /// so a duplicate being destroyed cannot remove the real service.
        /// </summary>
        public static void Unregister<T>(T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out object current) && ReferenceEquals(current, service))
            {
                Services.Remove(typeof(T));
            }
        }

        /// <summary>Gets the service for T, or false if none is registered (e.g. Play without Boot).</summary>
        public static bool TryGet<T>(out T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out object found))
            {
                service = (T)found;
                return true;
            }

            service = null;
            return false;
        }

        /// <summary>Gets the service for T. Logs an error and returns null if none is registered.</summary>
        public static T Get<T>() where T : class
        {
            if (TryGet(out T service))
            {
                return service;
            }

            Debug.LogError($"{nameof(ServiceLocator)}: no service registered for {typeof(T).Name}. Was the game started from the Boot scene?");
            return null;
        }

        /// <summary>Removes every service. For tests only.</summary>
        public static void Clear()
        {
            Services.Clear();
        }
    }
}
