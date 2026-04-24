using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Core;

internal sealed class TransientStamp : ITransientStamp
{
    public Guid Id { get; } = Guid.NewGuid();
}
