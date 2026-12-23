namespace AshLang.Ast.Expressions;

public sealed class DoubleLiteralExpression : Expression
{
    public DoubleLiteralExpression(double value, SourcePosition position)
        : base(position)
    {
        Value = value;
    }

    public double Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}