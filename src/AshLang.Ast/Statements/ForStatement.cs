using AshLang.Ast.Expressions;

namespace AshLang.Ast.Statements;

public sealed class ForStatement : Statement
{
    public ForStatement(
        AstNode? initializer,
        Expression? condition,
        Statement? iterator,
        BlockStatement body,
        SourcePosition position)
        : base(position)
    {
        Initializer = initializer;
        Condition = condition;
        Iterator = iterator;
        Body = body;
    }

    public AstNode? Initializer { get; }

    public Expression? Condition { get; }

    public Statement? Iterator { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}