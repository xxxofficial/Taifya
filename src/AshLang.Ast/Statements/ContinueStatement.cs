namespace AshLang.Ast.Statements;

public sealed class ContinueStatement : Statement
{
    public ContinueStatement(SourcePosition position)
        : base(position)
    {
    }

    public Statement? TargetLoop { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}