// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;

namespace nanoFramework.TestAdapter
{
    /// <summary>
    /// Resolves the dependencies of the adapter with its deps.json.
    /// </summary>
    internal static class DependencyResolution
    {
        private static AssemblyDependencyResolver s_resolver;
        private static bool s_initialized;

        internal static void Initialize()
        {
            if (s_initialized)
            {
                return;
            }

            s_initialized = true;

            try
            {
                string adapterPath = typeof(DependencyResolution).Assembly.Location;

                if (string.IsNullOrEmpty(adapterPath) || !File.Exists(Path.ChangeExtension(adapterPath, ".deps.json")))
                {
                    return;
                }

                s_resolver = new AssemblyDependencyResolver(adapterPath);

                AssemblyLoadContext.Default.Resolving += OnResolving;
                AssemblyLoadContext.Default.ResolvingUnmanagedDll += OnResolvingUnmanagedDll;
            }
            catch
            {
                // ignore any exceptions here, we don't want to fail the test adapter because of this
            }
        }

        private static Assembly OnResolving(AssemblyLoadContext context, AssemblyName name)
        {
            string path = s_resolver.ResolveAssemblyToPath(name);

            return path != null ? context.LoadFromAssemblyPath(path) : null;
        }

        private static IntPtr OnResolvingUnmanagedDll(Assembly requestingAssembly, string name)
        {
            string path = s_resolver.ResolveUnmanagedDllToPath(name);

            return path != null ? NativeLibrary.Load(path) : IntPtr.Zero;
        }
    }
}
