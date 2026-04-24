namespace Pr2.ModulesAndDi.Abstractions;

public interface IClock
{
    DateTimeOffset Now { get; }
}
