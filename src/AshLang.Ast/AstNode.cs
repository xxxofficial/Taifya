namespace AshLang.Ast;

public abstract class AstNode
{
    protected AstNode(SourcePosition position)
    {
        Position = position;
    }

    public SourcePosition Position { get; }

    public abstract void Accept(IAstVisitor visitor);
}