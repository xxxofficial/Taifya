using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;

namespace AshLang.Ast.Statements;

public sealed class ReturnStatement : Statement
{
    public ReturnStatement(Expression? expression, SourcePosition position)
        : base(position)
    {
        Expression = expression;
    }

    public Expression? Expression { get; }

    public FunctionDeclaration? EnclosingFunction { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}