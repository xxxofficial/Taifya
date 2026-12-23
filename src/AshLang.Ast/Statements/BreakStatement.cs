namespace AshLang.Ast.Statements;

public sealed class BreakStatement : Statement
{
    public BreakStatement(SourcePosition position)
        : base(position)
    {
    }

    public Statement? TargetLoop { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}