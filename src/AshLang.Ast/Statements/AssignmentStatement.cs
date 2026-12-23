using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;

namespace AshLang.Ast.Statements;

public sealed class AssignmentStatement : Statement
{
    public AssignmentStatement(string name, Expression value, SourcePosition position)
        : base(position)
    {
        Name = name;
        Value = value;
    }

    public string Name { get; }

    public Expression Value { get; }

    public Declaration? ResolvedDeclaration { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}