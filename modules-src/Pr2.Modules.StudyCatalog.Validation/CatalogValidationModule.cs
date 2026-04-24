using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Validation;

public sealed class CatalogValidationModule : IAppModule
{
    public string Name => "Catalog.Validation";
    public IReadOnlyCollection<string> Requires => new[] { "Catalog.Core" };
    public int ContractMajorVersion => ModuleContract.MajorVersion;

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IStudyTaskRule, TitleRequiredRule>();
        services.AddSingleton<IStudyTaskRule, TopicRequiredRule>();
        services.AddSingleton<IStudyTaskRule, DifficultyRangeRule>();
        services.AddSingleton<IAppAction, ValidateCatalogAction>();
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
