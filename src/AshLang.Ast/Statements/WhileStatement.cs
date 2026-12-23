using AshLang.Ast.Expressions;

namespace AshLang.Ast.Statements;

public sealed class WhileStatement : Statement
{
    public WhileStatement(Expression condition, BlockStatement body, SourcePosition position)
        : base(position)
    {
        Condition = condition;
        Body = body;
    }

    public Expression Condition { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}