namespace Pr2.ModulesAndDi.Runtime;

public static class PathHelpers
{
    public static string ResolveAgainstCurrentDirectory(string path)
    {
        if (Path.IsPathRooted(path))
        {
            return Path.GetFullPath(path);
        }

        return Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), path));
    }
}
