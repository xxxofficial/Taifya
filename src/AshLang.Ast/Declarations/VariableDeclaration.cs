using AshLang.Ast.Expressions;

namespace AshLang.Ast.Declarations;

public sealed class VariableDeclaration : Declaration
{
    public VariableDeclaration(string name, AstType type, Expression? initializer, SourcePosition position)
        : base(name, position)
    {
        Type = type;
        Initializer = initializer;
    }

    public AstType Type { get; }

    public Expression? Initializer { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}