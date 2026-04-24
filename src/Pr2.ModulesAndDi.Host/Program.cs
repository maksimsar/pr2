using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pr2.ModulesAndDi.Abstractions;
using Pr2.ModulesAndDi.Runtime;

return await ProgramEntry.RunAsync(args);

internal static class ProgramEntry
{
    public static async Task<int> RunAsync(string[] args)
    {
        var configPath = ResolveConfigPath(args);

        var bootstrapConfiguration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(configPath, optional: false, reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "PR2_")
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(bootstrapConfiguration);
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSimpleConsole(options =>
            {
                options.SingleLine = true;
                options.TimestampFormat = "HH:mm:ss ";
            });
            builder.SetMinimumLevel(LogLevel.Information);
        });

        using var bootstrapProvider = services.BuildServiceProvider();
        var logger = bootstrapProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Host");

        try
        {
            var modulesPath = bootstrapConfiguration["ModulesPath"] ?? "artifacts/modules";
            var enabledModules = bootstrapConfiguration.GetSection("EnabledModules").Get<string[]>() ?? Array.Empty<string>();

            logger.LogInformation("Конфигурация загружена из {ConfigPath}", Path.GetFullPath(configPath));
            logger.LogInformation("Каталог модулей: {ModulesPath}", PathHelpers.ResolveAgainstCurrentDirectory(modulesPath));

            var discoveredModules = ModuleCatalog.DiscoverFromDirectory(modulesPath, logger);
            var orderedModules = ModuleCatalog.BuildExecutionOrder(discoveredModules, enabledModules);

            logger.LogInformation("Порядок запуска модулей: {Order}", string.Join(" -> ", orderedModules.Select(module => module.Name)));

            foreach (var module in orderedModules)
            {
                logger.LogInformation("Регистрация служб: {ModuleName}", module.Name);
                module.RegisterServices(services);
            }

            using var provider = services.BuildServiceProvider(validateScopes: true);
            foreach (var module in orderedModules)
            {
                logger.LogInformation("Инициализация модуля: {ModuleName}", module.Name);
                await module.InitializeAsync(provider, CancellationToken.None);
            }

            var actions = provider.GetServices<IAppAction>().ToArray();
            logger.LogInformation("Количество действий модулей: {ActionCount}", actions.Length);

            foreach (var action in actions)
            {
                logger.LogInformation("Выполнение действия: {ActionTitle}", action.Title);
                await action.ExecuteAsync(CancellationToken.None);
            }

            logger.LogInformation("Работа приложения завершена успешно.");
            return 0;
        }
        catch (ModuleLoadException ex)
        {
            Console.Error.WriteLine($"Ошибка загрузки модулей: {ex.Message}");
            return 2;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Непредвиденная ошибка: {ex.Message}");
            return 1;
        }
    }

    private static string ResolveConfigPath(string[] args)
    {
        for (var i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], "--config", StringComparison.OrdinalIgnoreCase))
            {
                return args[i + 1];
            }
        }

        return "configs/default.json";
    }
}
