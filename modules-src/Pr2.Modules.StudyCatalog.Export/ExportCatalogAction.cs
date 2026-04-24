using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Pr2.ModulesAndDi.Abstractions;
using Pr2.ModulesAndDi.Runtime;

namespace Pr2.Modules.StudyCatalog.Export;

internal sealed class ExportCatalogAction : IAppAction
{
    private readonly IStudyTaskRepository _repository;
    private readonly IValidationReporter _reporter;
    private readonly IClock _clock;
    private readonly IConfiguration _configuration;

    public ExportCatalogAction(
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

    public string Title => "Экспорт каталога в JSON";

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var outputPath = _configuration["OutputPath"] ?? "artifacts/output";
        var fullOutputPath = PathHelpers.ResolveAgainstCurrentDirectory(outputPath);
        Directory.CreateDirectory(fullOutputPath);

        var payload = new
        {
            generatedAt = _clock.Now,
            tasks = _repository.GetAll(),
            findings = _reporter.GetAll()
        };

        var filePath = Path.Combine(fullOutputPath, "tasks-export.json");
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(filePath, json, cancellationToken);
        Console.WriteLine($"[Export] Файл экспорта записан: {filePath}");
    }
}
