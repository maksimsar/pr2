namespace Pr2.ModulesAndDi.Abstractions;

public interface IValidationReporter
{
    void Clear();
    void Add(ValidationFinding finding);
    IReadOnlyList<ValidationFinding> GetAll();
}
