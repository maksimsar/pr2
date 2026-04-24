using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.CycleA;

public sealed class CycleAModule : IAppModule
{
    public string Name => "Catalog.CycleA";
    public IReadOnlyCollection<string> Requires => new[] { "Catalog.CycleB" };
    public int ContractMajorVersion => ModuleContract.MajorVersion;

    public void RegisterServices(IServiceCollection services)
    {
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
