using Pr2.ModulesAndDi.Abstractions;

namespace Pr2.Modules.StudyCatalog.Validation;

internal sealed class ValidateCatalogAction : IAppAction
{
    private readonly IStudyTaskRepository _repository;
    private readonly IEnumerable<IStudyTaskRule> _rules;
    private readonly IValidationReporter _reporter;

    public ValidateCatalogAction(
        IStudyTaskRepository repository,
        IEnumerable<IStudyTaskRule> rules,
        IValidationReporter reporter)
    {
        _repository = repository;
        _rules = rules;
        _reporter = reporter;
    }

    public string Title => "Проверка задач каталога";

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _reporter.Clear();

        foreach (var task in _repository.GetAll())
        {
            foreach (var rule in _rules)
            {
                foreach (var finding in rule.Validate(task))
                {
                    _reporter.Add(finding);
                }
            }
        }

        Console.WriteLine($"[Validation] Найдено ошибок: {_reporter.GetAll().Count}");
        return Task.CompletedTask;
    }
}
