using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Report;

public sealed class CatalogReportModule : IAppModule
{
    public string Name => "Catalog.Report";
    public IReadOnlyCollection<string> Requires => new[] { "Catalog.Core", "Catalog.Validation" };
    public int ContractMajorVersion => ModuleContract.MajorVersion;

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IAppAction, BuildSummaryReportAction>();
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
