namespace Pr2.ModulesAndDi.Abstractions;

public interface IStudyTaskRule
{
    string Name { get; }
    IEnumerable<ValidationFinding> Validate(StudyTaskItem item);
}
