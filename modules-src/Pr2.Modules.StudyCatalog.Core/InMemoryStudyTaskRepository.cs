using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Core;

internal sealed class InMemoryStudyTaskRepository : IStudyTaskRepository
{
    private readonly List<StudyTaskItem> _items = new();
    private readonly object _sync = new();

    public void Seed(IEnumerable<StudyTaskItem> items)
    {
        lock (_sync)
        {
            if (_items.Count > 0)
            {
                return;
            }

            _items.AddRange(items.OrderBy(item => item.Id));
        }
    }

    public IReadOnlyList<StudyTaskItem> GetAll()
    {
        lock (_sync)
        {
            return _items.OrderBy(item => item.Id).ToArray();
        }
    }
}
