using Microsoft.Extensions.DependencyInjection;

namespace Pr2.ModulesAndDi.Abstractions;

public interface IAppModule
{
    string Name { get; }
    IReadOnlyCollection<string> Requires { get; }
    int ContractMajorVersion { get; }
    void RegisterServices(IServiceCollection services);
    Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken);
}
