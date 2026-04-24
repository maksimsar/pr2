namespace Pr2.ModulesAndDi.Abstractions;

public sealed record ValidationFinding(int TaskId, string Rule, string Message);
