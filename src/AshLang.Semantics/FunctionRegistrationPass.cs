using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Statements;

namespace AshLang.Semantics;

internal sealed class FunctionRegistrationPass : AbstractPass
{
    private readonly SemanticContext _context;
    private HashSet<string> _seenParameters = new(StringComparer.Ordinal);

    public FunctionRegistrationPass(SemanticContext context)
    {
        _context = context;
    }

    public override void Visit(ProgramNode node)
    {
        base.Visit(node);

        if (!_context.Functions.TryGetValue(SemanticContext.EntryPointName, out FunctionDeclaration? entryPoint))
        {
            throw new SemanticException(
                $"Entry point function '{SemanticContext.EntryPointName}' was not found",
                node.Position);
        }

        if (entryPoint.Parameters.Count != 0 || entryPoint.ReturnType != AstType.Int)
        {
            throw new SemanticException(
                $"Entry point must have signature 'func {SemanticContext.EntryPointName}() -> int'",
                entryPoint.Position);
        }

        node.EntryPoint = entryPoint;
    }

    public override void Visit(ParameterDeclaration node)
    {
        if (!SemanticContext.IsValueType(node.Type))
        {
            throw new SemanticException(
                $"Type '{SemanticContext.FormatType(node.Type)}' cannot be used for parameter '{node.Name}'",
                node.Position);
        }

        if (!_seenParameters.Add(node.Name))
        {
            FunctionDeclaration function = CurrentFunction
                ?? throw new InvalidOperationException("Parameter declaration outside of a function.");
            throw new SemanticException(
                $"Parameter '{node.Name}' is already declared in function '{function.Name}'",
                node.Position);
        }
    }

    protected override void OnEnterFunction(FunctionDeclaration node)
    {
        if (!_context.Functions.TryAdd(node.Name, node))
        {
            throw new SemanticException($"Function '{node.Name}' is already declared", node.Position);
        }

        _seenParameters = new HashSet<string>(StringComparer.Ordinal);
    }

    protected override void VisitFunctionBody(BlockStatement body)
    {
    }
}