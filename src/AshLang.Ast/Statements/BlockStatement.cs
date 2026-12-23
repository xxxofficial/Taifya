namespace AshLang.Ast.Statements;

public sealed class BlockStatement : Statement
{
    public BlockStatement(IReadOnlyList<AstNode> items, SourcePosition position)
        : base(position)
    {
        Items = items;
    }

    public IReadOnlyList<AstNode> Items { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}