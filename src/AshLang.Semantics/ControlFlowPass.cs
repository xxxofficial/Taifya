using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;

namespace AshLang.Semantics;

internal sealed class ControlFlowPass : AbstractPass
{
    private readonly Stack<HashSet<Declaration>> _savedStates = new();
    private HashSet<Declaration> _initialized = [];

    public override void Visit(ParameterDeclaration node)
    {
        _ = _initialized.Add(node);
    }

    public override void Visit(VariableDeclaration node)
    {
        base.Visit(node);
        if (node.Initializer is not null)
        {
            _ = _initialized.Add(node);
        }
    }

    public override void Visit(AssignmentStatement node)
    {
        base.Visit(node);

        Declaration declaration = node.ResolvedDeclaration
            ?? throw new InvalidOperationException($"Assignment target '{node.Name}' was not resolved.");
        _ = _initialized.Add(declaration);
    }

    public override void Visit(VariableExpression node)
    {
        Declaration declaration = node.ResolvedDeclaration
            ?? throw new InvalidOperationException($"Variable '{node.Name}' was not resolved.");
        if (!_initialized.Contains(declaration))
        {
            throw new SemanticException($"Variable '{node.Name}' is used before initialization", node.Position);
        }
    }

    public override void Visit(BreakStatement node)
    {
        Statement targetLoop = CurrentLoop
            ?? throw new SemanticException("'break' statement can only be used inside a loop", node.Position);

        node.TargetLoop = targetLoop;
    }

    public override void Visit(ContinueStatement node)
    {
        Statement targetLoop = CurrentLoop
            ?? throw new SemanticException("'continue' statement can only be used inside a loop", node.Position);

        node.TargetLoop = targetLoop;
    }

    protected override void OnEnterFunction(FunctionDeclaration node)
    {
        _savedStates.Push(_initialized);
        _initialized = [];
    }

    protected override void OnExitFunction(FunctionDeclaration node)
    {
        _initialized = _savedStates.Pop();
    }

    protected override void VisitFunctionBody(BlockStatement body)
    {
        base.VisitFunctionBody(body);

        FunctionDeclaration function = CurrentFunction
            ?? throw new InvalidOperationException("Function body visited outside of a function.");
        if (function.ReturnType != AstType.Void && !GuaranteesReturn(body))
        {
            throw new SemanticException(
                $"Not all code paths in function '{function.Name}' return a value",
                function.Position);
        }
    }

    protected override void VisitIfBranches(IfStatement node)
    {
        HashSet<Declaration> beforeIf = [.. _initialized];

        HashSet<Declaration> thenInitialized = [.. beforeIf];
        _initialized = thenInitialized;
        VisitThenBranch(node.ThenBranch);

        if (node.ElseBranch is null)
        {
            _initialized = beforeIf;
            return;
        }

        HashSet<Declaration> elseInitialized = [.. beforeIf];
        _initialized = elseInitialized;
        VisitElseBranch(node.ElseBranch);

        bool thenExits = GuaranteesExit(node.ThenBranch);
        bool elseExits = GuaranteesExit(node.ElseBranch);

        if (thenExits && !elseExits)
        {
            _initialized = elseInitialized;
        }
        else if (!thenExits && elseExits)
        {
            _initialized = thenInitialized;
        }
        else if (!thenExits && !elseExits)
        {
            thenInitialized.IntersectWith(elseInitialized);
            _initialized = thenInitialized;
        }
        else
        {
            _initialized = beforeIf;
        }
    }

    protected override void VisitLoopBody(Statement loop, BlockStatement body)
    {
        HashSet<Declaration> beforeLoop = [.. _initialized];
        _initialized = [.. beforeLoop];
        try
        {
            base.VisitLoopBody(loop, body);
        }
        finally
        {
            _initialized = beforeLoop;
        }
    }

    protected override void VisitForIterator(ForStatement node)
    {
        HashSet<Declaration> beforeIterator = [.. _initialized];
        _initialized = [.. beforeIterator];
        try
        {
            base.VisitForIterator(node);
        }
        finally
        {
            _initialized = beforeIterator;
        }
    }

    private static bool GuaranteesReturn(Statement statement)
    {
        return statement switch
        {
            ReturnStatement => true,
            BlockStatement block => block.Items.Any(item => item is Statement inner && GuaranteesReturn(inner)),
            IfStatement ifStatement => ifStatement.ElseBranch is not null
                && GuaranteesReturn(ifStatement.ThenBranch)
                && GuaranteesReturn(ifStatement.ElseBranch),
            _ => false,
        };
    }

    private static bool GuaranteesExit(Statement statement)
    {
        return statement switch
        {
            ReturnStatement or BreakStatement or ContinueStatement => true,
            BlockStatement block => block.Items.Any(item => item is Statement inner && GuaranteesExit(inner)),
            IfStatement ifStatement => ifStatement.ElseBranch is not null
                && GuaranteesExit(ifStatement.ThenBranch)
                && GuaranteesExit(ifStatement.ElseBranch),
            _ => false,
        };
    }
}