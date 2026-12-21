using AshLang.Ast;

namespace AshLang.Execution;

public sealed class CallFrame
{
    public CallFrame(AstType returnType)
    {
        ReturnType = returnType;
        CurrentScope = new Scope();
    }

    public AstType ReturnType { get; }

    public Scope CurrentScope { get; private set; }

    public bool HasReturned { get; private set; }

    public int? ReturnValue { get; private set; }

    public void EnterScope()
    {
        CurrentScope = new Scope(CurrentScope);
    }

    public void ExitScope()
    {
        CurrentScope = CurrentScope.Parent
            ?? throw new InvalidOperationException("Cannot exit the root scope of a call frame.");
    }

    public void SetReturn(int? value)
    {
        HasReturned = true;
        ReturnValue = value;
    }
}