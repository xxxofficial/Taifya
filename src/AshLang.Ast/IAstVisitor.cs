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

    void Visit(IntegerLiteralExpression node);

    void Visit(VariableExpression node);

    void Visit(UnaryExpression node);

    void Visit(BinaryExpression node);

    void Visit(CallExpression node);
}