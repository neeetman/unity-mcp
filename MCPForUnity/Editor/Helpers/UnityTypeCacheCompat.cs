using System;
using System.Collections.Generic;
using System.Reflection;
#if UNITY_2019_4_OR_NEWER
using UnityEditor;
#endif

namespace MCPForUnity.Editor.Helpers
{
    /// <summary>
    /// Part of MCP for Unity's compat-shim family (see UnityCompatShims.cs in Runtime/Helpers).
    /// UnityEditor.TypeCache was added in Unity 2019.2. Older editors (2018.4) get the same queries
    /// answered by scanning the loaded assemblies once per domain.
    /// </summary>
    internal static class UnityTypeCacheCompat
    {
        public static IList<Type> GetTypesDerivedFrom<T>()
        {
            return GetTypesDerivedFrom(typeof(T));
        }

        public static IList<Type> GetTypesDerivedFrom(Type baseType)
        {
#if UNITY_2019_4_OR_NEWER
            return TypeCache.GetTypesDerivedFrom(baseType);
#else
            var result = new List<Type>();
            foreach (var type in AllTypes())
            {
                if (type != baseType && baseType.IsAssignableFrom(type))
                    result.Add(type);
            }
            return result;
#endif
        }

        public static IList<Type> GetTypesWithAttribute<TAttribute>() where TAttribute : Attribute
        {
#if UNITY_2019_4_OR_NEWER
            return TypeCache.GetTypesWithAttribute<TAttribute>();
#else
            var result = new List<Type>();
            foreach (var type in AllTypes())
            {
                try
                {
                    if (type.IsDefined(typeof(TAttribute), false))
                        result.Add(type);
                }
                catch (Exception)
                {
                    // Types whose attributes cannot be loaded are skipped, as TypeCache would.
                }
            }
            return result;
#endif
        }

        public static IList<MethodInfo> GetMethodsWithAttribute<TAttribute>() where TAttribute : Attribute
        {
#if UNITY_2019_4_OR_NEWER
            return TypeCache.GetMethodsWithAttribute<TAttribute>();
#else
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic
                | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;
            var result = new List<MethodInfo>();
            foreach (var type in AllTypes())
            {
                MethodInfo[] methods;
                try
                {
                    methods = type.GetMethods(flags);
                }
                catch (Exception)
                {
                    continue;
                }

                foreach (var method in methods)
                {
                    try
                    {
                        if (method.IsDefined(typeof(TAttribute), false))
                            result.Add(method);
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            return result;
#endif
        }

#if !UNITY_2019_4_OR_NEWER
        private static List<Type> _allTypes;

        private static List<Type> AllTypes()
        {
            if (_allTypes != null)
                return _allTypes;

            var types = new List<Type>();
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic)
                    continue;

                try
                {
                    types.AddRange(assembly.GetTypes());
                }
                catch (ReflectionTypeLoadException ex)
                {
                    foreach (var type in ex.Types)
                    {
                        if (type != null)
                            types.Add(type);
                    }
                }
                catch (Exception)
                {
                }
            }

            _allTypes = types;
            return types;
        }
#endif
    }
}
