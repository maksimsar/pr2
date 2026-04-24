namespace Pr2.ModulesAndDi.Abstractions;

public interface IStudyTaskRepository
{
    void Seed(IEnumerable<StudyTaskItem> items);
    IReadOnlyList<StudyTaskItem> GetAll();
}
