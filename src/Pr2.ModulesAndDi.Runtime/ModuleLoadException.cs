namespace Pr2.ModulesAndDi.Runtime;

public sealed class ModuleLoadException : Exception
{
    public ModuleLoadException(string message) : base(message)
    {
    }
}
