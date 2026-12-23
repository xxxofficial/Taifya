namespace AshLang.Execution;

public sealed class CallFrame
{
    public CallFrame()
    {
        CurrentScope = new Scope();
        ReturnValue = RuntimeValue.Void;
    }

    public Scope CurrentScope { get; private set; }

    public ControlFlowState FlowState { get; private set; }

    public RuntimeValue ReturnValue { get; private set; }

    public void EnterScope()
    {
        CurrentScope = new Scope(CurrentScope);
    }

    public void ExitScope()
    {
        CurrentScope = CurrentScope.Parent
            ?? throw new InvalidOperationException("Cannot exit the root scope of a call frame.");
    }

    public void SetReturn(RuntimeValue value)
    {
        FlowState = ControlFlowState.Returning;
        ReturnValue = value;
    }

    public void SetBreak()
    {
        FlowState = ControlFlowState.Breaking;
    }

    public void SetContinue()
    {
        FlowState = ControlFlowState.Continuing;
    }

    public void ResetFlow()
    {
        FlowState = ControlFlowState.Normal;
    }
}