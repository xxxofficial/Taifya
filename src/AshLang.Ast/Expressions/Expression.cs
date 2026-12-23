namespace AshLang.Ast.Expressions;

public abstract class Expression : AstNode
{
    protected Expression(SourcePosition position)
        : base(position)
    {
    }

    public AstType? ResultType { get; set; }
}