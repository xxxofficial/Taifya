using AshLang.Ast.Expressions;

namespace AshLang.Ast.Statements;

public sealed class IfStatement : Statement
{
    public IfStatement(
        Expression condition,
        BlockStatement thenBranch,
        Statement? elseBranch,
        SourcePosition position)
        : base(position)
    {
        Condition = condition;
        ThenBranch = thenBranch;
        ElseBranch = elseBranch;
    }

    public Expression Condition { get; }

    public BlockStatement ThenBranch { get; }

    public Statement? ElseBranch { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}