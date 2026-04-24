using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Abstractions;
using Pr2.ModulesAndDi.Runtime;
using Xunit;

namespace Pr2.ModulesAndDi.Tests;

public sealed class ModuleCatalogTests
{
    [Fact]
    public void Порядок_запуска_учитывает_ветвящиеся_зависимости()
    {
        var core = new FakeModule("Core", Array.Empty<string>());
        var logging = new FakeModule("Logging", new[] { "Core" });
        var validation = new FakeModule("Validation", new[] { "Core" });
        var report = new FakeModule("Report", new[] { "Validation" });

        var discovered = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase)
        {
            [core.Name] = core,
            [logging.Name] = logging,
            [validation.Name] = validation,
            [report.Name] = report
        };

        var order = ModuleCatalog.BuildExecutionOrder(
            discovered,
            new[] { "Core", "Logging", "Validation", "Report" });

        var names = order.Select(module => module.Name).ToArray();

        Assert.Equal("Core", names[0]);
        Assert.True(Array.IndexOf(names, "Validation") < Array.IndexOf(names, "Report"));
    }

    [Fact]
    public void Отсутствующий_модуль_даёт_понятную_ошибку()
    {
        var discovered = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase)
        {
            ["Core"] = new FakeModule("Core", Array.Empty<string>())
        };

        var ex = Assert.Throws<ModuleLoadException>(() =>
            ModuleCatalog.BuildExecutionOrder(discovered, new[] { "Core", "Ghost" }));

        Assert.Contains("Модуль не найден", ex.Message);
        Assert.Contains("Ghost", ex.Message);
    }

    [Fact]
    public void Отсутствующая_зависимость_даёт_понятную_ошибку()
    {
        var validation = new FakeModule("Validation", new[] { "Core" });

        var discovered = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase)
        {
            [validation.Name] = validation,
            ["Core"] = new FakeModule("Core", Array.Empty<string>())
        };

        var ex = Assert.Throws<ModuleLoadException>(() =>
            ModuleCatalog.BuildExecutionOrder(discovered, new[] { "Validation" }));

        Assert.Contains("Не хватает модуля для зависимости", ex.Message);
        Assert.Contains("Core", ex.Message);
    }

    [Fact]
    public void Циклическая_зависимость_обнаруживается()
    {
        var a = new FakeModule("A", new[] { "B" });
        var b = new FakeModule("B", new[] { "A" });

        var discovered = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase)
        {
            [a.Name] = a,
            [b.Name] = b
        };

        var ex = Assert.Throws<ModuleLoadException>(() =>
            ModuleCatalog.BuildExecutionOrder(discovered, new[] { "A", "B" }));

        Assert.Contains("циклическая", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Зависимости_внедряются_контейнером()
    {
        var services = new ServiceCollection();
        services.AddSingleton<MarkerService>();

        var provider = services.BuildServiceProvider();

        var module = new FakeModule("A", Array.Empty<string>())
        {
            OnInitialize = serviceProvider =>
            {
                var marker = serviceProvider.GetRequiredService<MarkerService>();
                Assert.NotNull(marker);
            }
        };

        await module.InitializeAsync(provider, CancellationToken.None);
    }

    [Fact]
    public void Несовместимая_версия_контракта_блокируется()
    {
        var ex = Assert.Throws<ModuleLoadException>(() =>
            ModuleCatalog.DiscoverFromAssemblies(new[] { typeof(IncompatibleModule).Assembly }));

        Assert.Contains("несовместимую версию контракта", ex.Message);
    }

    private sealed class MarkerService
    {
    }

    private sealed class FakeModule : IAppModule
    {
        public FakeModule()
        {
            Name = "Fake";
            Requires = Array.Empty<string>();
        }

        public FakeModule(string name, IReadOnlyCollection<string> requires)
        {
            Name = name;
            Requires = requires;
        }

        public string Name { get; }
        public IReadOnlyCollection<string> Requires { get; }
        public int ContractMajorVersion => ModuleContract.MajorVersion;
        public Action<IServiceProvider>? OnInitialize { get; init; }

        public void RegisterServices(IServiceCollection services)
        {
        }

        public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            OnInitialize?.Invoke(serviceProvider);
            return Task.CompletedTask;
        }
    }

    private sealed class IncompatibleModule : IAppModule
    {
        public string Name => "BadModule";
        public IReadOnlyCollection<string> Requires => Array.Empty<string>();
        public int ContractMajorVersion => ModuleContract.MajorVersion + 1;

        public void RegisterServices(IServiceCollection services)
        {
        }

        public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}