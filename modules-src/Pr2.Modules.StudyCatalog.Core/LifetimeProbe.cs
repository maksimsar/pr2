using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Core;

internal sealed class LifetimeProbe : ILifetimeProbe
{
    public Guid SingletonId { get; } = Guid.NewGuid();
}
