using AshLang.Ast;

namespace AshLang.Execution;

public sealed class Scope
{
    private readonly Dictionary<string, RuntimeValue?> _variables = new(StringComparer.Ordinal);

    public Scope(Scope? parent = null)
    {
        Parent = parent;
    }

    public Scope? Parent { get; }

    public void Declare(string name, RuntimeValue? initialValue, SourcePosition position)
    {
        if (!_variables.TryAdd(name, initialValue))
        {
            throw new RuntimeException($"Variable '{name}' is already declared in the current scope", position);
        }
    }

    public RuntimeValue Read(string name, SourcePosition position)
    {
        Scope owner = ResolveScope(name, position);
        RuntimeValue? value = owner._variables[name];
        return value
            ?? throw new RuntimeException($"Variable '{name}' is used before initialization", position);
    }

    public void Assign(string name, RuntimeValue value, SourcePosition position)
    {
        Scope owner = ResolveScope(name, position);
        owner._variables[name] = value;
    }

    private Scope ResolveScope(string name, SourcePosition position)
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

        throw new RuntimeException($"Unknown variable '{name}'", position);
    }
}