using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Validation;

internal sealed class TopicRequiredRule : IStudyTaskRule
{
    public string Name => "TopicRequired";

    public IEnumerable<ValidationFinding> Validate(StudyTaskItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Topic))
        {
            yield return new ValidationFinding(item.Id, Name, "Тема задачи не должна быть пустой.");
        }
    }
}
