namespace AshLang.Ast.Expressions;

public sealed class IntegerLiteralExpression : Expression
{
    public IntegerLiteralExpression(int value, SourcePosition position)
        : base(position)
    {
        Value = value;
    }

    public int Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}