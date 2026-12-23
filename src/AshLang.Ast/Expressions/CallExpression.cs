using AshLang.Ast.Declarations;

namespace AshLang.Ast.Expressions;

public sealed class CallExpression : Expression
{
    public CallExpression(string name, IReadOnlyList<Expression> arguments, SourcePosition position)
        : base(position)
    {
        Name = name;
        Arguments = arguments;
    }

    public string Name { get; }

    public IReadOnlyList<Expression> Arguments { get; }

    public FunctionDeclaration? ResolvedFunction { get; set; }

    public BuiltinFunctionKind? ResolvedBuiltin { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}