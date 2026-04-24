using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Validation;

internal sealed class TitleRequiredRule : IStudyTaskRule
{
    public string Name => "TitleRequired";

    public IEnumerable<ValidationFinding> Validate(StudyTaskItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Title))
        {
            yield return new ValidationFinding(item.Id, Name, "Заголовок задачи не должен быть пустым.");
        }
    }
}
