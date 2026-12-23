using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;

namespace AshLang.Execution;

public sealed class AstEvaluator : IAstVisitor
{
    private const int MaxCallDepth = 1000;

    private readonly IEnvironment _environment;
    private readonly Stack<RuntimeValue> _values = new();
    private readonly Stack<CallFrame> _callStack = new();

    public AstEvaluator(IEnvironment environment)
    {
        _environment = environment;
    }

    private CallFrame CurrentFrame
    {
        get
        {
            if (_callStack.Count == 0)
            {
                throw new InvalidOperationException("No active call frame.");
            }

            return _callStack.Peek();
        }
    }

    public int Evaluate(ProgramNode program)
    {
        _values.Clear();
        _callStack.Clear();

        program.Accept(this);

        return PopValue().AsInt();
    }

    public void Visit(ProgramNode node)
    {
        FunctionDeclaration entryPoint = node.EntryPoint
            ?? throw new InvalidOperationException("Program must pass semantic analysis before evaluation.");

        entryPoint.Accept(this);
    }

    public void Visit(FunctionDeclaration node)
    {
        if (_callStack.Count >= MaxCallDepth)
        {
            throw new RuntimeException("Maximum recursion depth exceeded", node.Position);
        }

        CallFrame frame = new();
        _callStack.Push(frame);

        try
        {
            for (int i = node.Parameters.Count - 1; i >= 0; i--)
            {
                node.Parameters[i].Accept(this);
            }

            ExecuteBlockItems(node.Body.Items, frame);

            if (node.ReturnType != AstType.Void && frame.FlowState != ControlFlowState.Returning)
            {
                throw new RuntimeException($"Function '{node.Name}' did not return a value", node.Position);
            }

            _values.Push(frame.ReturnValue);
        }
        finally
        {
            _ = _callStack.Pop();
        }
    }

    public void Visit(ParameterDeclaration node)
    {
        RuntimeValue value = PopValue();
        CurrentFrame.CurrentScope.Declare(node.Name, value, node.Position);
    }

    public void Visit(VariableDeclaration node)
    {
        RuntimeValue? initialValue = null;
        if (node.Initializer is not null)
        {
            node.Initializer.Accept(this);
            initialValue = PopValue();
        }

        CurrentFrame.CurrentScope.Declare(node.Name, initialValue, node.Position);
    }

    public void Visit(BlockStatement node)
    {
        CallFrame frame = CurrentFrame;
        frame.EnterScope();

        try
        {
            ExecuteBlockItems(node.Items, frame);
        }
        finally
        {
            frame.ExitScope();
        }
    }

    public void Visit(AssignmentStatement node)
    {
        node.Value.Accept(this);
        RuntimeValue value = PopValue();
        CurrentFrame.CurrentScope.Assign(node.Name, value, node.Position);
    }

    public void Visit(ExpressionStatement node)
    {
        node.Expression.Accept(this);
        _ = PopValue();
    }

    public void Visit(ReturnStatement node)
    {
        CallFrame frame = CurrentFrame;

        if (node.Expression is null)
        {
            frame.SetReturn(RuntimeValue.Void);
            return;
        }

        node.Expression.Accept(this);
        frame.SetReturn(PopValue());
    }

    public void Visit(IfStatement node)
    {
        node.Condition.Accept(this);
        if (PopValue().AsBool())
        {
            node.ThenBranch.Accept(this);
        }
        else
        {
            node.ElseBranch?.Accept(this);
        }
    }

    public void Visit(WhileStatement node)
    {
        CallFrame frame = CurrentFrame;

        while (true)
        {
            node.Condition.Accept(this);
            if (!PopValue().AsBool())
            {
                break;
            }

            node.Body.Accept(this);

            if (frame.FlowState == ControlFlowState.Breaking)
            {
                frame.ResetFlow();
                break;
            }

            if (frame.FlowState == ControlFlowState.Continuing)
            {
                frame.ResetFlow();
                continue;
            }

            if (frame.FlowState == ControlFlowState.Returning)
            {
                break;
            }
        }
    }

    public void Visit(ForStatement node)
    {
        CallFrame frame = CurrentFrame;
        frame.EnterScope();

        try
        {
            node.Initializer?.Accept(this);

            while (true)
            {
                if (node.Condition is not null)
                {
                    node.Condition.Accept(this);
                    if (!PopValue().AsBool())
                    {
                        break;
                    }
                }

                node.Body.Accept(this);

                if (frame.FlowState == ControlFlowState.Breaking)
                {
                    frame.ResetFlow();
                    break;
                }

                if (frame.FlowState == ControlFlowState.Returning)
                {
                    break;
                }

                if (frame.FlowState == ControlFlowState.Continuing)
                {
                    frame.ResetFlow();
                }

                node.Iterator?.Accept(this);
            }
        }
        finally
        {
            frame.ExitScope();
        }
    }

    public void Visit(BreakStatement node)
    {
        CurrentFrame.SetBreak();
    }

    public void Visit(ContinueStatement node)
    {
        CurrentFrame.SetContinue();
    }

    public void Visit(IntegerLiteralExpression node)
    {
        _values.Push(RuntimeValue.FromInt(node.Value));
    }

    public void Visit(DoubleLiteralExpression node)
    {
        _values.Push(RuntimeValue.FromDouble(node.Value));
    }

    public void Visit(BooleanLiteralExpression node)
    {
        _values.Push(RuntimeValue.FromBool(node.Value));
    }

    public void Visit(VariableExpression node)
    {
        RuntimeValue value = CurrentFrame.CurrentScope.Read(node.Name, node.Position);
        _values.Push(value);
    }

    public void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
        RuntimeValue operand = PopValue();

        RuntimeValue result = node.Operator switch
        {
            UnaryOperator.Plus => operand,
            UnaryOperator.Minus => EvaluateUnaryMinus(operand, node.Position),
            UnaryOperator.Not => RuntimeValue.FromBool(!operand.AsBool()),
            _ => throw new InvalidOperationException($"Unsupported unary operator '{node.Operator}'."),
        };

        _values.Push(result);
    }

    public void Visit(BinaryExpression node)
    {
        if (node.Operator == BinaryOperator.And)
        {
            node.Left.Accept(this);
            if (!PopValue().AsBool())
            {
                _values.Push(RuntimeValue.FromBool(false));
                return;
            }

            node.Right.Accept(this);
            _values.Push(RuntimeValue.FromBool(PopValue().AsBool()));
            return;
        }

        if (node.Operator == BinaryOperator.Or)
        {
            node.Left.Accept(this);
            if (PopValue().AsBool())
            {
                _values.Push(RuntimeValue.FromBool(true));
                return;
            }

            node.Right.Accept(this);
            _values.Push(RuntimeValue.FromBool(PopValue().AsBool()));
            return;
        }

        node.Left.Accept(this);
        node.Right.Accept(this);

        RuntimeValue right = PopValue();
        RuntimeValue left = PopValue();

        RuntimeValue result = EvaluateStrictBinary(left, node.Operator, right, node.Position);
        _values.Push(result);
    }

    public void Visit(CallExpression node)
    {
        if (node.ResolvedFunction is not null)
        {
            PushEvaluatedArguments(node.Arguments);
            node.ResolvedFunction.Accept(this);
            return;
        }

        if (node.ResolvedBuiltin is BuiltinFunctionKind builtin)
        {
            EvaluateBuiltin(node, builtin);
            return;
        }

        throw new InvalidOperationException($"Call target '{node.Name}' was not resolved by semantic analysis.");
    }

    private static RuntimeValue EvaluateUnaryMinus(RuntimeValue operand, SourcePosition position)
    {
        if (operand.Type == AstType.Double)
        {
            return RuntimeValue.FromDouble(-operand.AsDouble());
        }

        try
        {
            return RuntimeValue.FromInt(checked(-operand.AsInt()));
        }
        catch (OverflowException ex)
        {
            throw new RuntimeException("Integer overflow", position, ex);
        }
    }

    private static RuntimeValue EvaluateStrictBinary(
        RuntimeValue left,
        BinaryOperator op,
        RuntimeValue right,
        SourcePosition position)
    {
        if (op == BinaryOperator.Xor)
        {
            return RuntimeValue.FromBool(left.AsBool() ^ right.AsBool());
        }

        if (op is BinaryOperator.Equal or BinaryOperator.NotEqual)
        {
            bool areEqual = left.Type switch
            {
                AstType.Int => left.AsInt() == right.AsInt(),
                AstType.Double => left.AsDouble() == right.AsDouble(),
                AstType.Bool => left.AsBool() == right.AsBool(),
                _ => throw new InvalidOperationException($"Unsupported equality type '{left.Type}'."),
            };

            return RuntimeValue.FromBool(op == BinaryOperator.Equal ? areEqual : !areEqual);
        }

        if (left.Type == AstType.Double)
        {
            return EvaluateDoubleBinary(left.AsDouble(), op, right.AsDouble(), position);
        }

        return EvaluateIntBinary(left.AsInt(), op, right.AsInt(), position);
    }

    private static RuntimeValue EvaluateIntBinary(int left, BinaryOperator op, int right, SourcePosition position)
    {
        try
        {
            return op switch
            {
                BinaryOperator.Add => RuntimeValue.FromInt(checked(left + right)),
                BinaryOperator.Subtract => RuntimeValue.FromInt(checked(left - right)),
                BinaryOperator.Multiply => RuntimeValue.FromInt(checked(left * right)),
                BinaryOperator.Divide => RuntimeValue.FromInt(checked(left / right)),
                BinaryOperator.Modulo => RuntimeValue.FromInt(checked(left % right)),
                BinaryOperator.Less => RuntimeValue.FromBool(left < right),
                BinaryOperator.LessOrEqual => RuntimeValue.FromBool(left <= right),
                BinaryOperator.Greater => RuntimeValue.FromBool(left > right),
                BinaryOperator.GreaterOrEqual => RuntimeValue.FromBool(left >= right),
                _ => throw new InvalidOperationException($"Unsupported int binary operator '{op}'."),
            };
        }
        catch (DivideByZeroException ex)
        {
            throw new RuntimeException("Division by zero", position, ex);
        }
        catch (OverflowException ex)
        {
            throw new RuntimeException("Integer overflow", position, ex);
        }
    }

    private static RuntimeValue EvaluateDoubleBinary(double left, BinaryOperator op, double right, SourcePosition position)
    {
        if (op == BinaryOperator.Divide && right == 0.0)
        {
            throw new RuntimeException("Division by zero", position);
        }

        switch (op)
        {
            case BinaryOperator.Add:
                return RuntimeValue.FromDouble(EnsureFinite(left + right, position));
            case BinaryOperator.Subtract:
                return RuntimeValue.FromDouble(EnsureFinite(left - right, position));
            case BinaryOperator.Multiply:
                return RuntimeValue.FromDouble(EnsureFinite(left * right, position));
            case BinaryOperator.Divide:
                return RuntimeValue.FromDouble(EnsureFinite(left / right, position));
            case BinaryOperator.Less:
                return RuntimeValue.FromBool(left < right);
            case BinaryOperator.LessOrEqual:
                return RuntimeValue.FromBool(left <= right);
            case BinaryOperator.Greater:
                return RuntimeValue.FromBool(left > right);
            case BinaryOperator.GreaterOrEqual:
                return RuntimeValue.FromBool(left >= right);
            default:
                throw new InvalidOperationException($"Unsupported double binary operator '{op}'.");
        }
    }

    private static double EnsureFinite(double value, SourcePosition position)
    {
        if (!double.IsFinite(value))
        {
            throw new RuntimeException("Floating-point overflow", position);
        }

        return value;
    }

    private static RuntimeValue EvaluateAbs(RuntimeValue argument, SourcePosition position)
    {
        if (argument.Type == AstType.Double)
        {
            double value = Math.Abs(argument.AsDouble());
            return RuntimeValue.FromDouble(value == 0.0 ? 0.0 : value);
        }

        try
        {
            return RuntimeValue.FromInt(Math.Abs(argument.AsInt()));
        }
        catch (OverflowException ex)
        {
            throw new RuntimeException("Integer overflow", position, ex);
        }
    }

    private static RuntimeValue EvaluateExtremum(
        RuntimeValue[] args,
        Func<int, int, int> intSelector,
        Func<double, double, double> doubleSelector)
    {
        if (args[0].Type == AstType.Double)
        {
            double result = args[0].AsDouble();
            for (int i = 1; i < args.Length; i++)
            {
                result = doubleSelector(result, args[i].AsDouble());
            }

            return RuntimeValue.FromDouble(result);
        }

        int intResult = args[0].AsInt();
        for (int i = 1; i < args.Length; i++)
        {
            intResult = intSelector(intResult, args[i].AsInt());
        }

        return RuntimeValue.FromInt(intResult);
    }

    private static RuntimeValue EvaluateToInt(RuntimeValue argument, SourcePosition position)
    {
        double value = argument.AsDouble();
        try
        {
            return RuntimeValue.FromInt(checked((int)value));
        }
        catch (OverflowException ex)
        {
            throw new RuntimeException("Conversion to 'int' overflowed", position, ex);
        }
    }

    private void ExecuteBlockItems(IReadOnlyList<AstNode> items, CallFrame frame)
    {
        foreach (AstNode item in items)
        {
            item.Accept(this);
            if (frame.FlowState != ControlFlowState.Normal)
            {
                break;
            }
        }
    }

    private void EvaluateBuiltin(CallExpression node, BuiltinFunctionKind builtin)
    {
        switch (builtin)
        {
            case BuiltinFunctionKind.Print:
                RuntimeValue[] printArgs = EvaluateArguments(node.Arguments);
                PrintValue(printArgs[0]);
                _values.Push(RuntimeValue.Void);
                return;

            case BuiltinFunctionKind.ReadInt:
                _values.Push(RuntimeValue.FromInt(ReadIntChecked(node.Position)));
                return;

            case BuiltinFunctionKind.ReadDouble:
                _values.Push(RuntimeValue.FromDouble(ReadDoubleChecked(node.Position)));
                return;

            case BuiltinFunctionKind.Abs:
                RuntimeValue[] absArgs = EvaluateArguments(node.Arguments);
                _values.Push(EvaluateAbs(absArgs[0], node.Position));
                return;

            case BuiltinFunctionKind.Min:
                RuntimeValue[] minArgs = EvaluateArguments(node.Arguments);
                _values.Push(EvaluateExtremum(minArgs, Math.Min, Math.Min));
                return;

            case BuiltinFunctionKind.Max:
                RuntimeValue[] maxArgs = EvaluateArguments(node.Arguments);
                _values.Push(EvaluateExtremum(maxArgs, Math.Max, Math.Max));
                return;

            case BuiltinFunctionKind.ToInt:
                RuntimeValue[] toIntArgs = EvaluateArguments(node.Arguments);
                _values.Push(EvaluateToInt(toIntArgs[0], node.Position));
                return;

            case BuiltinFunctionKind.ToDouble:
                RuntimeValue[] toDoubleArgs = EvaluateArguments(node.Arguments);
                _values.Push(RuntimeValue.FromDouble(toDoubleArgs[0].AsInt()));
                return;

            default:
                throw new InvalidOperationException($"Unsupported builtin function '{builtin}'.");
        }
    }

    private int ReadIntChecked(SourcePosition position)
    {
        try
        {
            return _environment.ReadInt();
        }
        catch (Exception ex) when (ex is EndOfStreamException or FormatException or OverflowException)
        {
            throw new RuntimeException(ex.Message, position, ex);
        }
    }

    private double ReadDoubleChecked(SourcePosition position)
    {
        try
        {
            return _environment.ReadDouble();
        }
        catch (Exception ex) when (ex is EndOfStreamException or FormatException or OverflowException)
        {
            throw new RuntimeException(ex.Message, position, ex);
        }
    }

    private void PrintValue(RuntimeValue value)
    {
        switch (value.Type)
        {
            case AstType.Int:
                _environment.Print(value.AsInt());
                return;

            case AstType.Double:
                _environment.Print(value.AsDouble());
                return;

            case AstType.Bool:
                _environment.Print(value.AsBool());
                return;

            default:
                throw new InvalidOperationException($"Cannot print value of type '{value.Type}'.");
        }
    }

    private void PushEvaluatedArguments(IReadOnlyList<Expression> arguments)
    {
        foreach (Expression argument in arguments)
        {
            argument.Accept(this);
        }
    }

    private RuntimeValue[] EvaluateArguments(IReadOnlyList<Expression> arguments)
    {
        PushEvaluatedArguments(arguments);

        RuntimeValue[] values = new RuntimeValue[arguments.Count];
        for (int i = values.Length - 1; i >= 0; i--)
        {
            values[i] = PopValue();
        }

        return values;
    }

    private RuntimeValue PopValue()
    {
        if (_values.Count == 0)
        {
            throw new InvalidOperationException("Evaluation stack is empty.");
        }

        return _values.Pop();
    }
}