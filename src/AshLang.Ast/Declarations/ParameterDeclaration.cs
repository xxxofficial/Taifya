namespace AshLang.Ast.Declarations;

public sealed class ParameterDeclaration : Declaration
{
    public ParameterDeclaration(string name, AstType type)
    {
        Name = name;
        Type = type;
    }

    public string Name { get; }

    public AstType Type { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}