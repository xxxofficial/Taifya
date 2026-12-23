using AshLang.Ast.Declarations;

namespace AshLang.Ast;

public sealed class ProgramNode : AstNode
{
    public ProgramNode(IReadOnlyList<FunctionDeclaration> functions, SourcePosition position)
        : base(position)
    {
        Functions = functions;
    }

    public IReadOnlyList<FunctionDeclaration> Functions { get; }

    public FunctionDeclaration? EntryPoint { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}