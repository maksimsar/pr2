using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Export;

public sealed class CatalogExportModule : IAppModule
{
    public string Name => "Catalog.Export";
    public IReadOnlyCollection<string> Requires => new[] { "Catalog.Core", "Catalog.Validation" };
    public int ContractMajorVersion => ModuleContract.MajorVersion;

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IAppAction, ExportCatalogAction>();
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
