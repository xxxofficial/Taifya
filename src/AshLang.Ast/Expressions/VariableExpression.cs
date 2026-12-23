using AshLang.Ast.Declarations;

namespace AshLang.Ast.Expressions;

public sealed class VariableExpression : Expression
{
    public VariableExpression(string name, SourcePosition position)
        : base(position)
    {
        Name = name;
    }

    public string Name { get; }

    public Declaration? ResolvedDeclaration { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}