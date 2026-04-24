namespace Pr2.ModulesAndDi.Abstractions;

public interface IAppAction
{
    string Title { get; }
    Task ExecuteAsync(CancellationToken cancellationToken);
}
