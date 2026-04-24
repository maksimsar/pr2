using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Core;

internal sealed class InMemoryValidationReporter : IValidationReporter
{
    private readonly List<ValidationFinding> _findings = new();
    private readonly object _sync = new();

    public void Clear()
    {
        lock (_sync)
        {
            _findings.Clear();
        }
    }

    public void Add(ValidationFinding finding)
    {
        lock (_sync)
        {
            _findings.Add(finding);
        }
    }

    public IReadOnlyList<ValidationFinding> GetAll()
    {
        lock (_sync)
        {
            return _findings.ToArray();
        }
    }
}
