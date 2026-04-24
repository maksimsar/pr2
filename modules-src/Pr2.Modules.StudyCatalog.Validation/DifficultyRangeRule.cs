using Microsoft.Extensions.Configuration;
using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Validation;

internal sealed class DifficultyRangeRule : IStudyTaskRule
{
    private readonly int _minDifficulty;
    private readonly int _maxDifficulty;

    public DifficultyRangeRule(IConfiguration configuration)
    {
        _minDifficulty = configuration.GetValue<int?>("Validation:MinDifficulty") ?? 1;
        _maxDifficulty = configuration.GetValue<int?>("Validation:MaxDifficulty") ?? 10;
    }

    public string Name => "DifficultyRange";

    public IEnumerable<ValidationFinding> Validate(StudyTaskItem item)
    {
        if (item.Difficulty < _minDifficulty || item.Difficulty > _maxDifficulty)
        {
            yield return new ValidationFinding(item.Id, Name, $"Сложность должна быть в диапазоне от {_minDifficulty} до {_maxDifficulty}.");
        }
    }
}
