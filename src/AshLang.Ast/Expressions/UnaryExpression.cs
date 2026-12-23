namespace AshLang.Ast.Expressions;

public sealed class UnaryExpression : Expression
{
    public UnaryExpression(UnaryOperator op, Expression operand, SourcePosition position)
        : base(position)
    {
        Operator = op;
        Operand = operand;
    }

    public UnaryOperator Operator { get; }

    public Expression Operand { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}