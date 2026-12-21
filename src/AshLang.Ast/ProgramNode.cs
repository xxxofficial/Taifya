using AshLang.Ast.Declarations;

namespace AshLang.Ast;

public sealed class ProgramNode : AstNode
{
    public ProgramNode(IReadOnlyList<FunctionDeclaration> functions)
    {
        Functions = functions;
    }

    public IReadOnlyList<FunctionDeclaration> Functions { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}