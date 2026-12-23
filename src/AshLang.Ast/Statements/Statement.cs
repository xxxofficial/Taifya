namespace AshLang.Ast.Statements;

public abstract class Statement : AstNode
{
    protected Statement(SourcePosition position)
        : base(position)
    {
    }
}