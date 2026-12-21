using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;

namespace AshLang.Execution;

public sealed class AstEvaluator : IAstVisitor
{
    private const int MaxCallDepth = 1000;
    private const string EntryPointName = "maz";

    private readonly IEnvironment _environment;
    private readonly Stack<int?> _values = new();
    private readonly Stack<CallFrame> _callStack = new();
    private readonly Dictionary<string, FunctionDeclaration> _functions = new(StringComparer.Ordinal);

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
        _functions.Clear();

        program.Accept(this);

        return PopInt();
    }

    public void Visit(ProgramNode node)
    {
        foreach (FunctionDeclaration function in node.Functions)
        {
            if (!_functions.TryAdd(function.Name, function))
            {
                throw new InvalidOperationException($"Function '{function.Name}' is already declared.");
            }
        }

        if (!_functions.TryGetValue(EntryPointName, out FunctionDeclaration? entryPoint))
        {
            throw new InvalidOperationException($"Entry point function '{EntryPointName}' was not found.");
        }

        if (entryPoint.Parameters.Count != 0 || entryPoint.ReturnType != AstType.Int)
        {
            throw new InvalidOperationException($"Entry point must have signature 'func {EntryPointName}() -> int'.");
        }

        entryPoint.Accept(this);
    }

    public void Visit(FunctionDeclaration node)
    {
        if (_callStack.Count >= MaxCallDepth)
        {
            throw new InvalidOperationException("Maximum recursion depth exceeded.");
        }

        CallFrame frame = new(node.ReturnType);
        _callStack.Push(frame);

        try
        {
            for (int i = node.Parameters.Count - 1; i >= 0; i--)
            {
                node.Parameters[i].Accept(this);
            }

            ExecuteBlockItems(node.Body.Items, frame);

            if (node.ReturnType == AstType.Int && !frame.HasReturned)
            {
                throw new InvalidOperationException($"Function '{node.Name}' did not return a value.");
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
        ValidateVariableType(node.Type);
        int value = PopInt();
        CurrentFrame.CurrentScope.Declare(node.Name, value);
    }

    public void Visit(VariableDeclaration node)
    {
        ValidateVariableType(node.Type);

        int? initialValue = null;
        if (node.Initializer is not null)
        {
            node.Initializer.Accept(this);
            initialValue = PopInt();
        }

        CurrentFrame.CurrentScope.Declare(node.Name, initialValue);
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
        int value = PopInt();
        CurrentFrame.CurrentScope.Assign(node.Name, value);
    }

    public void Visit(ExpressionStatement node)
    {
        node.Expression.Accept(this);
        EnsureStackNotEmpty();
        _ = _values.Pop();
    }

    public void Visit(ReturnStatement node)
    {
        CallFrame frame = CurrentFrame;

        if (frame.ReturnType == AstType.Void)
        {
            if (node.Expression is not null)
            {
                throw new InvalidOperationException("Void function cannot return a value.");
            }

            frame.SetReturn(null);
            return;
        }

        if (node.Expression is null)
        {
            throw new InvalidOperationException("Function returning 'int' must return a value.");
        }

        node.Expression.Accept(this);
        frame.SetReturn(PopInt());
    }

    public void Visit(IntegerLiteralExpression node)
    {
        _values.Push(node.Value);
    }

    public void Visit(VariableExpression node)
    {
        int value = CurrentFrame.CurrentScope.Read(node.Name);
        _values.Push(value);
    }

    public void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
        int operand = PopInt();

        int result = node.Operator switch
        {
            UnaryOperator.Plus => operand,
            UnaryOperator.Minus => checked(-operand),
            _ => throw new InvalidOperationException($"Unsupported unary operator '{node.Operator}'."),
        };

        _values.Push(result);
    }

    public void Visit(BinaryExpression node)
    {
        node.Left.Accept(this);
        ValidateValueIsInt();
        node.Right.Accept(this);

        int right = PopInt();
        int left = PopInt();

        int result = node.Operator switch
        {
            BinaryOperator.Add => checked(left + right),
            BinaryOperator.Subtract => checked(left - right),
            BinaryOperator.Multiply => checked(left * right),
            BinaryOperator.Divide => checked(left / right),
            _ => throw new InvalidOperationException($"Unsupported binary operator '{node.Operator}'."),
        };

        _values.Push(result);
    }

    public void Visit(CallExpression node)
    {
        if (_functions.TryGetValue(node.Name, out FunctionDeclaration? userFunction))
        {
            ValidateExactArity(node.Name, node.Arguments.Count, userFunction.Parameters.Count);
            PushEvaluatedArguments(node.Arguments);
            userFunction.Accept(this);
            return;
        }

        EvaluateBuiltin(node);
    }

    private static void ValidateVariableType(AstType type)
    {
        if (type != AstType.Int)
        {
            throw new InvalidOperationException($"Type '{type}' cannot be used for a variable or parameter.");
        }
    }

    private static void ValidateExactArity(string name, int actual, int expected)
    {
        if (actual != expected)
        {
            throw new InvalidOperationException(
                $"Function '{name}' expects {expected} argument(s), got {actual}.");
        }
    }

    private static void ValidateMinimumArity(string name, int actual, int minimum)
    {
        if (actual < minimum)
        {
            throw new InvalidOperationException(
                $"Function '{name}' expects at least {minimum} arguments, got {actual}.");
        }
    }

    private static int EvaluateExtremum(int[] args, Func<int, int, int> selector)
    {
        int result = args[0];
        for (int i = 1; i < args.Length; i++)
        {
            result = selector(result, args[i]);
        }

        return result;
    }

    private static int UnwrapInt(int? value)
    {
        return value
            ?? throw new InvalidOperationException("Void expression cannot be used as an integer value.");
    }

    private void ExecuteBlockItems(IReadOnlyList<AstNode> items, CallFrame frame)
    {
        foreach (AstNode item in items)
        {
            item.Accept(this);
            if (frame.HasReturned)
            {
                break;
            }
        }
    }

    private void EvaluateBuiltin(CallExpression node)
    {
        switch (node.Name)
        {
            case "print":
                ValidateExactArity(node.Name, node.Arguments.Count, 1);
                int[] printArgs = EvaluateArguments(node.Arguments);
                _environment.Print(printArgs[0]);
                _values.Push(null);
                return;

            case "readInt":
                ValidateExactArity(node.Name, node.Arguments.Count, 0);
                _values.Push(_environment.ReadInt());
                return;

            case "abs":
                ValidateExactArity(node.Name, node.Arguments.Count, 1);
                int[] absArgs = EvaluateArguments(node.Arguments);
                _values.Push(Math.Abs(absArgs[0]));
                return;

            case "min":
                ValidateMinimumArity(node.Name, node.Arguments.Count, 2);
                int[] minArgs = EvaluateArguments(node.Arguments);
                _values.Push(EvaluateExtremum(minArgs, Math.Min));
                return;

            case "max":
                ValidateMinimumArity(node.Name, node.Arguments.Count, 2);
                int[] maxArgs = EvaluateArguments(node.Arguments);
                _values.Push(EvaluateExtremum(maxArgs, Math.Max));
                return;

            default:
                throw new InvalidOperationException($"Unknown function '{node.Name}'.");
        }
    }

    private void PushEvaluatedArguments(IReadOnlyList<Expression> arguments)
    {
        foreach (Expression argument in arguments)
        {
            argument.Accept(this);
            ValidateValueIsInt();
        }
    }

    private int[] EvaluateArguments(IReadOnlyList<Expression> arguments)
    {
        PushEvaluatedArguments(arguments);

        int[] values = new int[arguments.Count];
        for (int i = values.Length - 1; i >= 0; i--)
        {
            values[i] = PopInt();
        }

        return values;
    }

    private void EnsureStackNotEmpty()
    {
        if (_values.Count == 0)
        {
            throw new InvalidOperationException("Evaluation stack is empty.");
        }
    }

    private void ValidateValueIsInt()
    {
        EnsureStackNotEmpty();
        _ = UnwrapInt(_values.Peek());
    }

    private int PopInt()
    {
        EnsureStackNotEmpty();
        return UnwrapInt(_values.Pop());
    }
}