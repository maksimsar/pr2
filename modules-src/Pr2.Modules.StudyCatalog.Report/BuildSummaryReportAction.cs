using System.Text;
using Microsoft.Extensions.Configuration;
using Pr2.ModulesAndDi.Abstractions;
using Pr2.ModulesAndDi.Runtime;

namespace Pr2.Modules.StudyCatalog.Report;

internal sealed class BuildSummaryReportAction : IAppAction
{
    private readonly IStudyTaskRepository _repository;
    private readonly IValidationReporter _reporter;
    private readonly IClock _clock;
    private readonly IConfiguration _configuration;

    public BuildSummaryReportAction(
        IStudyTaskRepository repository,
        IValidationReporter reporter,
        IClock clock,
        IConfiguration configuration)
    {
        _repository = repository;
        _reporter = reporter;
        _clock = clock;
        _configuration = configuration;
    }

    public string Title => "Формирование текстового отчёта";

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var outputPath = _configuration["OutputPath"] ?? "artifacts/output";
        var fullOutputPath = PathHelpers.ResolveAgainstCurrentDirectory(outputPath);
        Directory.CreateDirectory(fullOutputPath);

        var report = new StringBuilder();
        report.AppendLine("Сводный отчёт по каталогу учебных задач");
        report.AppendLine($"Сформирован: {_clock.Now:O}");
        report.AppendLine($"Количество задач: {_repository.GetAll().Count}");
        report.AppendLine($"Количество ошибок валидации: {_reporter.GetAll().Count}");
        report.AppendLine();
        report.AppendLine("Ошибки:");

        foreach (var finding in _reporter.GetAll())
        {
            report.AppendLine($"- Task #{finding.TaskId}: {finding.Rule} — {finding.Message}");
        }

        var filePath = Path.Combine(fullOutputPath, "tasks-report.txt");
        await File.WriteAllTextAsync(filePath, report.ToString(), cancellationToken);
        Console.WriteLine($"[Report] Текстовый отчёт записан: {filePath}");
    }
}
