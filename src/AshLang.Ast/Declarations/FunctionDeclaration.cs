using AshLang.Ast.Statements;

namespace AshLang.Ast.Declarations;

public sealed class FunctionDeclaration : Declaration
{
    public FunctionDeclaration(
        string name,
        IReadOnlyList<ParameterDeclaration> parameters,
        AstType returnType,
        BlockStatement body,
        SourcePosition position)
        : base(name, position)
    {
        Parameters = parameters;
        ReturnType = returnType;
        Body = body;
    }

    public IReadOnlyList<ParameterDeclaration> Parameters { get; }

    public AstType ReturnType { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}