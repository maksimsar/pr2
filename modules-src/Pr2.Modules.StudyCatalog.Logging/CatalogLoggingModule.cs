using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Logging;

public sealed class CatalogLoggingModule : IAppModule
{
    public string Name => "Catalog.Logging";
    public IReadOnlyCollection<string> Requires => new[] { "Catalog.Core" };
    public int ContractMajorVersion => ModuleContract.MajorVersion;

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IAppAction, LogCatalogStateAction>();
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
