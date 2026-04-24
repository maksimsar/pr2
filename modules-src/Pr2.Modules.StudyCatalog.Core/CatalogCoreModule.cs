using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Core;

public sealed class CatalogCoreModule : IAppModule
{
    public string Name => "Catalog.Core";
    public IReadOnlyCollection<string> Requires => Array.Empty<string>();
    public int ContractMajorVersion => ModuleContract.MajorVersion;

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IStudyTaskRepository, InMemoryStudyTaskRepository>();
        services.AddSingleton<IValidationReporter, InMemoryValidationReporter>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<ILifetimeProbe, LifetimeProbe>();
        services.AddTransient<ITransientStamp, TransientStamp>();
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var repository = serviceProvider.GetRequiredService<IStudyTaskRepository>();
        var seedTasks = configuration.GetSection("SeedTasks").Get<List<StudyTaskItem>>() ?? new List<StudyTaskItem>();
        repository.Seed(seedTasks);
        return Task.CompletedTask;
    }
}
