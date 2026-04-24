using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Logging;

internal sealed class LogCatalogStateAction : IAppAction
{
    private readonly IStudyTaskRepository _repository;
    private readonly ILifetimeProbe _lifetimeProbe;
    private readonly IServiceProvider _serviceProvider;
    private readonly IClock _clock;

    public LogCatalogStateAction(
        IStudyTaskRepository repository,
        ILifetimeProbe lifetimeProbe,
        IServiceProvider serviceProvider,
        IClock clock)
    {
        _repository = repository;
        _lifetimeProbe = lifetimeProbe;
        _serviceProvider = serviceProvider;
        _clock = clock;
    }

    public string Title => "Журнал состояния каталога и времён жизни";

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var tasks = _repository.GetAll();
        var transient1 = _serviceProvider.GetRequiredService<ITransientStamp>();
        var transient2 = _serviceProvider.GetRequiredService<ITransientStamp>();

        Console.WriteLine($"[Logging] {_clock.Now:O}");
        Console.WriteLine($"[Logging] Количество задач: {tasks.Count}");
        Console.WriteLine($"[Logging] SingletonId: {_lifetimeProbe.SingletonId}");
        Console.WriteLine($"[Logging] TransientId #1: {transient1.Id}");
        Console.WriteLine($"[Logging] TransientId #2: {transient2.Id}");

        return Task.CompletedTask;
    }
}
