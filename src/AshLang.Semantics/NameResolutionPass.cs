using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;

namespace AshLang.Semantics;

internal sealed class NameResolutionPass : AbstractPass
{
    private readonly SemanticContext _context;
    private readonly Stack<Dictionary<string, Declaration>> _scopes = new();

    public NameResolutionPass(SemanticContext context)
    {
        _context = context;
    }

    public override void Visit(ParameterDeclaration node)
    {
        Declare(node);
    }

    public override void Visit(BlockStatement node)
    {
        EnterScope();
        try
        {
            base.Visit(node);
        }
        finally
        {
            ExitScope();
        }
    }

    public override void Visit(VariableDeclaration node)
    {
        base.Visit(node);
        Declare(node);
    }

    public override void Visit(AssignmentStatement node)
    {
        base.Visit(node);
        node.ResolvedDeclaration = ResolveVariable(node.Name, node.Position);
    }

    public override void Visit(VariableExpression node)
    {
        node.ResolvedDeclaration = ResolveVariable(node.Name, node.Position);
    }

    public override void Visit(CallExpression node)
    {
        base.Visit(node);

        if (_context.Functions.TryGetValue(node.Name, out FunctionDeclaration? userFunction))
        {
            node.ResolvedFunction = userFunction;
            node.ResolvedBuiltin = null;
            return;
        }

        if (SemanticContext.TryResolveBuiltin(node.Name, out BuiltinFunctionKind builtin))
        {
            node.ResolvedFunction = null;
            node.ResolvedBuiltin = builtin;
            return;
        }

        throw new SemanticException($"Unknown function '{node.Name}'", node.Position);
    }

    protected override void OnEnterFunction(FunctionDeclaration node)
    {
        EnterScope();
    }

    protected override void OnExitFunction(FunctionDeclaration node)
    {
        ExitScope();
    }

    protected override void OnEnterFor(ForStatement node)
    {
        EnterScope();
    }

    protected override void OnExitFor(ForStatement node)
    {
        ExitScope();
    }

    private void EnterScope()
    {
        _scopes.Push(new Dictionary<string, Declaration>(StringComparer.Ordinal));
    }

    private void ExitScope()
    {
        _ = _scopes.Pop();
    }

    private void Declare(Declaration declaration)
    {
        Dictionary<string, Declaration> currentScope = _scopes.Peek();
        if (!currentScope.TryAdd(declaration.Name, declaration))
        {
            throw new SemanticException(
                $"Variable '{declaration.Name}' is already declared in the current scope",
                declaration.Position);
        }
    }

    private Declaration ResolveVariable(string name, SourcePosition position)
    {
        foreach (Dictionary<string, Declaration> scope in _scopes)
        {
            if (scope.TryGetValue(name, out Declaration? declaration))
            {
                return declaration;
            }
        }

        throw new SemanticException($"Unknown variable '{name}'", position);
    }
}