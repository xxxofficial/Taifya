using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;

namespace AshLang.Ast;

public interface IAstVisitor
{
    void Visit(ProgramNode node);

    void Visit(FunctionDeclaration node);

    void Visit(ParameterDeclaration node);

    void Visit(VariableDeclaration node);

    void Visit(BlockStatement node);

    void Visit(AssignmentStatement node);

    void Visit(ExpressionStatement node);

    void Visit(ReturnStatement node);

    void Visit(IfStatement node);

    void Visit(WhileStatement node);

    void Visit(ForStatement node);

    void Visit(BreakStatement node);

    void Visit(ContinueStatement node);

    void Visit(IntegerLiteralExpression node);

    void Visit(DoubleLiteralExpression node);

    void Visit(BooleanLiteralExpression node);

    void Visit(VariableExpression node);

    void Visit(UnaryExpression node);

    void Visit(BinaryExpression node);

    void Visit(CallExpression node);
}