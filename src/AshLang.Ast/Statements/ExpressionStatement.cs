using AshLang.Ast.Expressions;

namespace AshLang.Ast.Statements;

public sealed class ExpressionStatement : Statement
{
    public ExpressionStatement(Expression expression, SourcePosition position)
        : base(position)
    {
        Expression = expression;
    }

    public Expression Expression { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}