namespace AshLang.Ast.Declarations;

public sealed class ParameterDeclaration : Declaration
{
    public ParameterDeclaration(string name, AstType type, SourcePosition position)
        : base(name, position)
    {
        Type = type;
    }

    public AstType Type { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}