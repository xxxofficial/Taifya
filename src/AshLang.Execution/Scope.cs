namespace AshLang.Execution;

public sealed class Scope
{
    private readonly Dictionary<string, int?> _variables = new(StringComparer.Ordinal);

    public Scope(Scope? parent = null)
    {
        Parent = parent;
    }

    public Scope? Parent { get; }

    public void Declare(string name, int? initialValue)
    {
        if (!_variables.TryAdd(name, initialValue))
        {
            throw new InvalidOperationException($"Variable '{name}' is already declared in the current scope.");
        }
    }

    public int Read(string name)
    {
        Scope owner = ResolveScope(name);
        int? value = owner._variables[name];
        return value
            ?? throw new InvalidOperationException($"Variable '{name}' is used before initialization.");
    }

    public void Assign(string name, int value)
    {
        Scope owner = ResolveScope(name);
        owner._variables[name] = value;
    }

    private Scope ResolveScope(string name)
    {
        Scope? current = this;
        while (current is not null)
        {
            if (current._variables.ContainsKey(name))
            {
                return current;
            }

            current = current.Parent;
        }

        throw new InvalidOperationException($"Unknown variable '{name}'.");
    }
}