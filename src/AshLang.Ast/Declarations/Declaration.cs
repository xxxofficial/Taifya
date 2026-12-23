namespace AshLang.Ast.Declarations;

public abstract class Declaration : AstNode
{
    protected Declaration(string name, SourcePosition position)
        : base(position)
    {
        Name = name;
    }

    public string Name { get; }
}