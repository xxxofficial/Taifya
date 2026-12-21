using System.Globalization;

using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;
using AshLang.Lexer;

using AshLexer = AshLang.Lexer.Lexer;

namespace AshLang.Parser;

public class Parser
{
    private readonly AshLexer _lexer;
    private Token _current;

    public Parser(string code)
    {
        _lexer = new AshLexer(code);
        _current = _lexer.ReadToken();
    }

    public ProgramNode ParseProgram()
    {
        List<FunctionDeclaration> functions = new();
        functions.Add(ParseFunctionDeclaration());

        while (_current.Type == TokenType.Func)
        {
            functions.Add(ParseFunctionDeclaration());
        }

        Match(TokenType.EndOfFile);
        return new ProgramNode(functions);
    }

    private FunctionDeclaration ParseFunctionDeclaration()
    {
        Match(TokenType.Func);
        string name = MatchIdentifier();
        Match(TokenType.LeftParen);
        List<ParameterDeclaration> parameters = ParseParameterList();
        Match(TokenType.RightParen);
        Match(TokenType.Arrow);
        AstType returnType = ParseReturnType();
        BlockStatement body = ParseBlock();
        return new FunctionDeclaration(name, parameters, returnType, body);
    }

    private List<ParameterDeclaration> ParseParameterList()
    {
        List<ParameterDeclaration> parameters = new();
        if (_current.Type == TokenType.RightParen)
        {
            return parameters;
        }

        parameters.Add(ParseParameter());
        while (_current.Type == TokenType.Comma)
        {
            Advance();
            parameters.Add(ParseParameter());
        }

        return parameters;
    }

    private ParameterDeclaration ParseParameter()
    {
        AstType type = ParseVariableType();
        string name = MatchIdentifier();
        return new ParameterDeclaration(name, type);
    }

    private AstType ParseVariableType()
    {
        Match(TokenType.Int);
        return AstType.Int;
    }

    private AstType ParseReturnType()
    {
        if (_current.Type == TokenType.Int)
        {
            Advance();
            return AstType.Int;
        }

        if (_current.Type == TokenType.Void)
        {
            Advance();
            return AstType.Void;
        }

        throw new InvalidOperationException(
            $"Expected return type 'int' or 'void', got {_current.Type} ('{_current.Lexeme}') at {_current.Line}:{_current.Column}");
    }

    private BlockStatement ParseBlock()
    {
        Match(TokenType.LeftBrace);
        List<AstNode> items = new();

        while (_current.Type != TokenType.RightBrace && _current.Type != TokenType.EndOfFile)
        {
            items.Add(ParseBlockItem());
        }

        Match(TokenType.RightBrace);
        return new BlockStatement(items);
    }

    private AstNode ParseBlockItem()
    {
        if (_current.Type == TokenType.Int)
        {
            return ParseVariableDeclaration();
        }

        return ParseStatement();
    }

    private VariableDeclaration ParseVariableDeclaration()
    {
        AstType type = ParseVariableType();
        string name = MatchIdentifier();
        Expression? initializer = null;

        if (_current.Type == TokenType.Assign)
        {
            Advance();
            initializer = ParseExpression();
        }

        Match(TokenType.Semicolon);
        return new VariableDeclaration(name, type, initializer);
    }

    private Statement ParseStatement()
    {
        if (_current.Type == TokenType.LeftBrace)
        {
            return ParseBlock();
        }

        if (_current.Type == TokenType.Return)
        {
            return ParseReturnStatement();
        }

        if (_current.Type == TokenType.Identifier)
        {
            return ParseIdentifierStatement();
        }

        Expression expression = ParseExpression();
        Match(TokenType.Semicolon);
        return new ExpressionStatement(expression);
    }

    private ReturnStatement ParseReturnStatement()
    {
        Match(TokenType.Return);
        Expression? expression = null;

        if (_current.Type != TokenType.Semicolon)
        {
            expression = ParseExpression();
        }

        Match(TokenType.Semicolon);
        return new ReturnStatement(expression);
    }

    private Statement ParseIdentifierStatement()
    {
        string name = MatchIdentifier();

        if (_current.Type == TokenType.Assign)
        {
            Advance();
            Expression value = ParseExpression();
            Match(TokenType.Semicolon);
            return new AssignmentStatement(name, value);
        }

        Expression primary = ParseIdentifierPrimaryTail(name);
        Expression expression = ParseExpressionTail(primary);
        Match(TokenType.Semicolon);
        return new ExpressionStatement(expression);
    }

    private Expression ParseExpression()
    {
        return ParseAdditiveExpression();
    }

    private Expression ParseExpressionTail(Expression primary)
    {
        Expression multiplicative = ParseMultiplicativeTail(primary);
        return ParseAdditiveTail(multiplicative);
    }

    private Expression ParseAdditiveExpression()
    {
        Expression left = ParseMultiplicativeExpression();
        return ParseAdditiveTail(left);
    }

    private Expression ParseAdditiveTail(Expression left)
    {
        while (_current.Type is TokenType.Plus or TokenType.Minus)
        {
            BinaryOperator op = _current.Type == TokenType.Plus
                ? BinaryOperator.Add
                : BinaryOperator.Subtract;
            Advance();
            Expression right = ParseMultiplicativeExpression();
            left = new BinaryExpression(left, op, right);
        }

        return left;
    }

    private Expression ParseMultiplicativeExpression()
    {
        Expression left = ParseUnaryExpression();
        return ParseMultiplicativeTail(left);
    }

    private Expression ParseMultiplicativeTail(Expression left)
    {
        while (_current.Type is TokenType.Multiply or TokenType.Divide)
        {
            BinaryOperator op = _current.Type == TokenType.Multiply
                ? BinaryOperator.Multiply
                : BinaryOperator.Divide;
            Advance();
            Expression right = ParseUnaryExpression();
            left = new BinaryExpression(left, op, right);
        }

        return left;
    }

    private Expression ParseUnaryExpression()
    {
        if (_current.Type == TokenType.Plus)
        {
            Advance();
            return new UnaryExpression(UnaryOperator.Plus, ParseUnaryExpression());
        }

        if (_current.Type == TokenType.Minus)
        {
            Advance();
            return new UnaryExpression(UnaryOperator.Minus, ParseUnaryExpression());
        }

        return ParsePrimaryExpression();
    }

    private Expression ParsePrimaryExpression()
    {
        if (_current.Type == TokenType.IntegerLiteral)
        {
            int value = int.Parse(_current.Lexeme, CultureInfo.InvariantCulture);
            Advance();
            return new IntegerLiteralExpression(value);
        }

        if (_current.Type == TokenType.LeftParen)
        {
            Advance();
            Expression value = ParseExpression();
            Match(TokenType.RightParen);
            return value;
        }

        if (_current.Type == TokenType.Identifier)
        {
            string name = MatchIdentifier();
            return ParseIdentifierPrimaryTail(name);
        }

        throw new InvalidOperationException(
            $"Unexpected token '{_current.Lexeme}' ({_current.Type}) at {_current.Line}:{_current.Column}");
    }

    private Expression ParseIdentifierPrimaryTail(string name)
    {
        if (_current.Type == TokenType.LeftParen)
        {
            Advance();
            List<Expression> arguments = ParseArgumentList();
            Match(TokenType.RightParen);
            return new CallExpression(name, arguments);
        }

        return new VariableExpression(name);
    }

    private List<Expression> ParseArgumentList()
    {
        List<Expression> arguments = new();
        if (_current.Type == TokenType.RightParen)
        {
            return arguments;
        }

        arguments.Add(ParseExpression());
        while (_current.Type == TokenType.Comma)
        {
            Advance();
            arguments.Add(ParseExpression());
        }

        return arguments;
    }

    private void Match(TokenType expected)
    {
        if (_current.Type != expected)
        {
            throw new InvalidOperationException(
                $"Expected {expected}, got {_current.Type} ('{_current.Lexeme}') at {_current.Line}:{_current.Column}");
        }

        Advance();
    }

    private string MatchIdentifier()
    {
        if (_current.Type != TokenType.Identifier)
        {
            throw new InvalidOperationException(
                $"Expected Identifier, got {_current.Type} ('{_current.Lexeme}') at {_current.Line}:{_current.Column}");
        }

        string name = _current.Lexeme;
        Advance();
        return name;
    }

    private void Advance()
    {
        _current = _lexer.ReadToken();
    }
}