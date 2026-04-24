using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.CycleB;

public sealed class CycleBModule : IAppModule
{
    public string Name => "Catalog.CycleB";
    public IReadOnlyCollection<string> Requires => new[] { "Catalog.CycleA" };
    public int ContractMajorVersion => ModuleContract.MajorVersion;

    public void RegisterServices(IServiceCollection services)
    {
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
