using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;

namespace AshLang.Semantics;

public abstract class AbstractPass : IAstVisitor
{
    private readonly Stack<Statement> _loopStack = new();

    protected FunctionDeclaration? CurrentFunction { get; private set; }

    protected Statement? CurrentLoop => _loopStack.Count > 0 ? _loopStack.Peek() : null;

    public virtual void Visit(ProgramNode node)
    {
        foreach (FunctionDeclaration function in node.Functions)
        {
            function.Accept(this);
        }
    }

    public virtual void Visit(FunctionDeclaration node)
    {
        FunctionDeclaration? previousFunction = CurrentFunction;
        CurrentFunction = node;
        OnEnterFunction(node);
        try
        {
            foreach (ParameterDeclaration parameter in node.Parameters)
            {
                parameter.Accept(this);
            }

            VisitFunctionBody(node.Body);
        }
        finally
        {
            OnExitFunction(node);
            CurrentFunction = previousFunction;
        }
    }

    public virtual void Visit(ParameterDeclaration node)
    {
    }

    public virtual void Visit(VariableDeclaration node)
    {
        node.Initializer?.Accept(this);
    }

    public virtual void Visit(BlockStatement node)
    {
        VisitBlockItems(node);
    }

    public virtual void Visit(AssignmentStatement node)
    {
        node.Value.Accept(this);
    }

    public virtual void Visit(ExpressionStatement node)
    {
        node.Expression.Accept(this);
    }

    public virtual void Visit(ReturnStatement node)
    {
        node.Expression?.Accept(this);
    }

    public virtual void Visit(IfStatement node)
    {
        node.Condition.Accept(this);
        VisitIfBranches(node);
    }

    public virtual void Visit(WhileStatement node)
    {
        node.Condition.Accept(this);
        VisitLoopBody(node, node.Body);
    }

    public virtual void Visit(ForStatement node)
    {
        OnEnterFor(node);
        try
        {
            node.Initializer?.Accept(this);
            node.Condition?.Accept(this);
            VisitLoopBody(node, node.Body);
            VisitForIterator(node);
        }
        finally
        {
            OnExitFor(node);
        }
    }

    public virtual void Visit(BreakStatement node)
    {
    }

    public virtual void Visit(ContinueStatement node)
    {
    }

    public virtual void Visit(IntegerLiteralExpression node)
    {
    }

    public virtual void Visit(DoubleLiteralExpression node)
    {
    }

    public virtual void Visit(BooleanLiteralExpression node)
    {
    }

    public virtual void Visit(VariableExpression node)
    {
    }

    public virtual void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
    }

    public virtual void Visit(BinaryExpression node)
    {
        node.Left.Accept(this);
        node.Right.Accept(this);
    }

    public virtual void Visit(CallExpression node)
    {
        foreach (Expression argument in node.Arguments)
        {
            argument.Accept(this);
        }
    }

    protected virtual void OnEnterFunction(FunctionDeclaration node)
    {
    }

    protected virtual void OnExitFunction(FunctionDeclaration node)
    {
    }

    protected virtual void VisitFunctionBody(BlockStatement body)
    {
        VisitBlockItems(body);
    }

    protected void VisitBlockItems(BlockStatement block)
    {
        foreach (AstNode item in block.Items)
        {
            item.Accept(this);
        }
    }

    protected virtual void VisitIfBranches(IfStatement node)
    {
        VisitThenBranch(node.ThenBranch);
        if (node.ElseBranch is not null)
        {
            VisitElseBranch(node.ElseBranch);
        }
    }

    protected virtual void VisitThenBranch(BlockStatement thenBranch)
    {
        thenBranch.Accept(this);
    }

    protected virtual void VisitElseBranch(Statement elseBranch)
    {
        elseBranch.Accept(this);
    }

    protected virtual void OnEnterFor(ForStatement node)
    {
    }

    protected virtual void OnExitFor(ForStatement node)
    {
    }

    protected virtual void VisitLoopBody(Statement loop, BlockStatement body)
    {
        _loopStack.Push(loop);
        try
        {
            body.Accept(this);
        }
        finally
        {
            _ = _loopStack.Pop();
        }
    }

    protected virtual void VisitForIterator(ForStatement node)
    {
        node.Iterator?.Accept(this);
    }
}