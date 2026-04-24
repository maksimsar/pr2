using System.Reflection;
using System.Runtime.Loader;
using Microsoft.Extensions.Logging;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.ModulesAndDi.Runtime;

public static class ModuleCatalog
{
    public static IReadOnlyDictionary<string, IAppModule> DiscoverFromDirectory(string modulesDirectory, ILogger? logger = null)
    {
        var fullDirectory = PathHelpers.ResolveAgainstCurrentDirectory(modulesDirectory);
        if (!Directory.Exists(fullDirectory))
        {
            throw new ModuleLoadException($"Каталог модулей не найден: {fullDirectory}");
        }

        var assemblyPaths = Directory
            .EnumerateFiles(fullDirectory, "*.dll", SearchOption.AllDirectories)
            .Where(path => Path.GetFileName(path).StartsWith("Pr2.Modules.", StringComparison.OrdinalIgnoreCase))
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (assemblyPaths.Length == 0)
        {
            throw new ModuleLoadException($"В каталоге {fullDirectory} не найдено ни одной сборки модуля.");
        }

        var assemblies = new List<Assembly>();
        foreach (var assemblyPath in assemblyPaths)
        {
            logger?.LogInformation("Загрузка сборки модуля {AssemblyPath}", assemblyPath);
            assemblies.Add(AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(assemblyPath)));
        }

        return DiscoverFromAssemblies(assemblies, logger);
    }

    public static IReadOnlyDictionary<string, IAppModule> DiscoverFromAssemblies(IEnumerable<Assembly> assemblies, ILogger? logger = null)
    {
        var modules = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase);

        foreach (var assembly in assemblies)
        {
            foreach (var type in GetLoadableTypes(assembly))
            {
                if (type.IsAbstract || type.IsInterface)
                {
                    continue;
                }

                if (!typeof(IAppModule).IsAssignableFrom(type))
                {
                    continue;
                }

                if (Activator.CreateInstance(type) is not IAppModule module)
                {
                    continue;
                }

                if (module.ContractMajorVersion != ModuleContract.MajorVersion)
                {
                    throw new ModuleLoadException(
                        $"Модуль {module.Name} использует несовместимую версию контракта {module.ContractMajorVersion}, ожидается {ModuleContract.MajorVersion}.");
                }

                if (modules.ContainsKey(module.Name))
                {
                    throw new ModuleLoadException($"Обнаружено повторяющееся имя модуля: {module.Name}");
                }

                logger?.LogInformation("Обнаружен модуль {ModuleName} из сборки {AssemblyName}", module.Name, assembly.GetName().Name);
                modules[module.Name] = module;
            }
        }

        return modules;
    }

    public static IReadOnlyList<IAppModule> BuildExecutionOrder(
        IReadOnlyDictionary<string, IAppModule> discoveredModules,
        IReadOnlyCollection<string> enabledModuleNames)
    {
        if (enabledModuleNames.Count == 0)
        {
            throw new ModuleLoadException("В конфигурации не указан ни один включенный модуль.");
        }

        var enabled = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase);
        foreach (var moduleName in enabledModuleNames)
        {
            if (!discoveredModules.TryGetValue(moduleName, out var module))
            {
                throw new ModuleLoadException($"Модуль не найден: {moduleName}");
            }

            enabled[moduleName] = module;
        }

        foreach (var module in enabled.Values)
        {
            foreach (var dependency in module.Requires)
            {
                if (!enabled.ContainsKey(dependency))
                {
                    throw new ModuleLoadException($"Не хватает модуля для зависимости: {module.Name} требует {dependency}");
                }
            }
        }

        var indegree = enabled.Values.ToDictionary(module => module.Name, _ => 0, StringComparer.OrdinalIgnoreCase);
        var edges = enabled.Values.ToDictionary(module => module.Name, _ => new List<string>(), StringComparer.OrdinalIgnoreCase);

        foreach (var module in enabled.Values)
        {
            foreach (var dependency in module.Requires)
            {
                edges[dependency].Add(module.Name);
                indegree[module.Name] += 1;
            }
        }

        var queue = new SortedSet<string>(indegree.Where(pair => pair.Value == 0).Select(pair => pair.Key), StringComparer.OrdinalIgnoreCase);
        var result = new List<IAppModule>();

        while (queue.Count > 0)
        {
            var current = queue.Min!;
            queue.Remove(current);
            result.Add(enabled[current]);

            foreach (var next in edges[current].OrderBy(name => name, StringComparer.OrdinalIgnoreCase))
            {
                indegree[next] -= 1;
                if (indegree[next] == 0)
                {
                    queue.Add(next);
                }
            }
        }

        if (result.Count != enabled.Count)
        {
            var stuck = indegree.Where(pair => pair.Value > 0).Select(pair => pair.Key).OrderBy(name => name, StringComparer.OrdinalIgnoreCase);
            throw new ModuleLoadException($"Обнаружена циклическая зависимость модулей: {string.Join(", ", stuck)}");
        }

        return result;
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(type => type is not null)!;
        }
    }
}
