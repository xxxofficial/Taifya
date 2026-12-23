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

    private SourcePosition CurrentPosition => new(_current.Line, _current.Column);

    public ProgramNode ParseProgram()
    {
        SourcePosition startPosition = CurrentPosition;
        List<FunctionDeclaration> functions = [ParseFunctionDeclaration()];

        while (_current.Type == TokenType.Func)
        {
            functions.Add(ParseFunctionDeclaration());
        }

        Match(TokenType.EndOfFile);
        return new ProgramNode(functions, startPosition);
    }

    private static bool IsValueTypeToken(TokenType tokenType)
    {
        return tokenType is TokenType.Int or TokenType.Double or TokenType.Bool;
    }

    private FunctionDeclaration ParseFunctionDeclaration()
    {
        SourcePosition position = CurrentPosition;
        Match(TokenType.Func);
        string name = MatchIdentifier();
        Match(TokenType.LeftParen);
        List<ParameterDeclaration> parameters = ParseParameterList();
        Match(TokenType.RightParen);
        Match(TokenType.Arrow);
        AstType returnType = ParseReturnType();
        BlockStatement body = ParseBlock();
        return new FunctionDeclaration(name, parameters, returnType, body, position);
    }

    private List<ParameterDeclaration> ParseParameterList()
    {
        List<ParameterDeclaration> parameters = [];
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
        SourcePosition position = CurrentPosition;
        AstType type = ParseValueType();
        string name = MatchIdentifier();
        return new ParameterDeclaration(name, type, position);
    }

    private AstType ParseValueType()
    {
        switch (_current.Type)
        {
            case TokenType.Int:
                Advance();
                return AstType.Int;

            case TokenType.Double:
                Advance();
                return AstType.Double;

            case TokenType.Bool:
                Advance();
                return AstType.Bool;

            default:
                throw CreateSyntaxError($"Expected type 'int', 'double', or 'bool', got {_current.Type} ('{_current.Lexeme}')");
        }
    }

    private AstType ParseReturnType()
    {
        if (_current.Type == TokenType.Void)
        {
            Advance();
            return AstType.Void;
        }

        if (IsValueTypeToken(_current.Type))
        {
            return ParseValueType();
        }

        throw CreateSyntaxError(
            $"Expected return type 'int', 'double', 'bool', or 'void', got {_current.Type} ('{_current.Lexeme}')");
    }

    private BlockStatement ParseBlock()
    {
        SourcePosition position = CurrentPosition;
        Match(TokenType.LeftBrace);
        List<AstNode> items = [];

        while (_current.Type != TokenType.RightBrace && _current.Type != TokenType.EndOfFile)
        {
            items.Add(ParseBlockItem());
        }

        Match(TokenType.RightBrace);
        return new BlockStatement(items, position);
    }

    private AstNode ParseBlockItem()
    {
        if (IsValueTypeToken(_current.Type))
        {
            return ParseVariableDeclaration();
        }

        return ParseStatement();
    }

    private VariableDeclaration ParseVariableDeclaration()
    {
        SourcePosition position = CurrentPosition;
        AstType type = ParseValueType();
        string name = MatchIdentifier();
        Expression? initializer = null;

        if (_current.Type == TokenType.Assign)
        {
            Advance();
            initializer = ParseExpression();
        }

        Match(TokenType.Semicolon);
        return new VariableDeclaration(name, type, initializer, position);
    }

    private Statement ParseStatement()
    {
        return _current.Type switch
        {
            TokenType.LeftBrace => ParseBlock(),
            TokenType.If => ParseIfStatement(),
            TokenType.While => ParseWhileStatement(),
            TokenType.For => ParseForStatement(),
            TokenType.Break => ParseBreakStatement(),
            TokenType.Continue => ParseContinueStatement(),
            TokenType.Return => ParseReturnStatement(),
            TokenType.Identifier => ParseIdentifierStatement(),
            _ => ParseExpressionStatement(),
        };
    }

    private IfStatement ParseIfStatement()
    {
        SourcePosition position = CurrentPosition;
        Match(TokenType.If);
        Match(TokenType.LeftParen);
        Expression condition = ParseExpression();
        Match(TokenType.RightParen);
        BlockStatement thenBranch = ParseBlock();
        Statement? elseBranch = null;

        if (_current.Type == TokenType.Else)
        {
            Advance();
            elseBranch = _current.Type == TokenType.If
                ? ParseIfStatement()
                : ParseBlock();
        }

        return new IfStatement(condition, thenBranch, elseBranch, position);
    }

    private WhileStatement ParseWhileStatement()
    {
        SourcePosition position = CurrentPosition;
        Match(TokenType.While);
        Match(TokenType.LeftParen);
        Expression condition = ParseExpression();
        Match(TokenType.RightParen);
        BlockStatement body = ParseBlock();
        return new WhileStatement(condition, body, position);
    }

    private ForStatement ParseForStatement()
    {
        SourcePosition position = CurrentPosition;
        Match(TokenType.For);
        Match(TokenType.LeftParen);

        AstNode? initializer = null;
        if (_current.Type == TokenType.Semicolon)
        {
            Advance();
        }
        else if (IsValueTypeToken(_current.Type))
        {
            initializer = ParseVariableDeclaration();
        }
        else
        {
            initializer = ParseSimpleStatement();
            Match(TokenType.Semicolon);
        }

        Expression? condition = null;
        if (_current.Type != TokenType.Semicolon)
        {
            condition = ParseExpression();
        }

        Match(TokenType.Semicolon);

        Statement? iterator = null;
        if (_current.Type != TokenType.RightParen)
        {
            iterator = ParseSimpleStatement();
        }

        Match(TokenType.RightParen);
        BlockStatement body = ParseBlock();
        return new ForStatement(initializer, condition, iterator, body, position);
    }

    private BreakStatement ParseBreakStatement()
    {
        SourcePosition position = CurrentPosition;
        Match(TokenType.Break);
        Match(TokenType.Semicolon);
        return new BreakStatement(position);
    }

    private ContinueStatement ParseContinueStatement()
    {
        SourcePosition position = CurrentPosition;
        Match(TokenType.Continue);
        Match(TokenType.Semicolon);
        return new ContinueStatement(position);
    }

    private ReturnStatement ParseReturnStatement()
    {
        SourcePosition position = CurrentPosition;
        Match(TokenType.Return);
        Expression? expression = null;

        if (_current.Type != TokenType.Semicolon)
        {
            expression = ParseExpression();
        }

        Match(TokenType.Semicolon);
        return new ReturnStatement(expression, position);
    }

    private Statement ParseIdentifierStatement()
    {
        Statement statement = ParseIdentifierSimpleStatement();
        Match(TokenType.Semicolon);
        return statement;
    }

    private ExpressionStatement ParseExpressionStatement()
    {
        SourcePosition position = CurrentPosition;
        Expression expression = ParseExpression();
        Match(TokenType.Semicolon);
        return new ExpressionStatement(expression, position);
    }

    private Statement ParseSimpleStatement()
    {
        if (_current.Type == TokenType.Identifier)
        {
            return ParseIdentifierSimpleStatement();
        }

        SourcePosition position = CurrentPosition;
        Expression expression = ParseExpression();
        return new ExpressionStatement(expression, position);
    }

    private Statement ParseIdentifierSimpleStatement()
    {
        SourcePosition position = CurrentPosition;
        string name = MatchIdentifier();

        if (_current.Type == TokenType.Assign)
        {
            Advance();
            Expression value = ParseExpression();
            return new AssignmentStatement(name, value, position);
        }

        Expression primary = ParseIdentifierPrimaryTail(name, position);
        Expression expression = ParseExpressionTail(primary);
        return new ExpressionStatement(expression, position);
    }

    private Expression ParseExpression()
    {
        return ParseLogicalOrExpression();
    }

    private Expression ParseExpressionTail(Expression primary)
    {
        Expression multiplicative = ParseMultiplicativeTail(primary);
        Expression additive = ParseAdditiveTail(multiplicative);
        Expression relational = ParseRelationalTail(additive);
        Expression equality = ParseEqualityTail(relational);
        Expression xor = ParseLogicalXorTail(equality);
        Expression and = ParseLogicalAndTail(xor);
        return ParseLogicalOrTail(and);
    }

    private Expression ParseLogicalOrExpression()
    {
        Expression left = ParseLogicalAndExpression();
        return ParseLogicalOrTail(left);
    }

    private Expression ParseLogicalOrTail(Expression left)
    {
        while (_current.Type == TokenType.Or)
        {
            SourcePosition position = CurrentPosition;
            Advance();
            Expression right = ParseLogicalAndExpression();
            left = new BinaryExpression(left, BinaryOperator.Or, right, position);
        }

        return left;
    }

    private Expression ParseLogicalAndExpression()
    {
        Expression left = ParseLogicalXorExpression();
        return ParseLogicalAndTail(left);
    }

    private Expression ParseLogicalAndTail(Expression left)
    {
        while (_current.Type == TokenType.And)
        {
            SourcePosition position = CurrentPosition;
            Advance();
            Expression right = ParseLogicalXorExpression();
            left = new BinaryExpression(left, BinaryOperator.And, right, position);
        }

        return left;
    }

    private Expression ParseLogicalXorExpression()
    {
        Expression left = ParseEqualityExpression();
        return ParseLogicalXorTail(left);
    }

    private Expression ParseLogicalXorTail(Expression left)
    {
        while (_current.Type == TokenType.Xor)
        {
            SourcePosition position = CurrentPosition;
            Advance();
            Expression right = ParseEqualityExpression();
            left = new BinaryExpression(left, BinaryOperator.Xor, right, position);
        }

        return left;
    }

    private Expression ParseEqualityExpression()
    {
        Expression left = ParseRelationalExpression();
        return ParseEqualityTail(left);
    }

    private Expression ParseEqualityTail(Expression left)
    {
        while (_current.Type is TokenType.Equal or TokenType.NotEqual)
        {
            SourcePosition position = CurrentPosition;
            BinaryOperator op = _current.Type == TokenType.Equal
                ? BinaryOperator.Equal
                : BinaryOperator.NotEqual;
            Advance();
            Expression right = ParseRelationalExpression();
            left = new BinaryExpression(left, op, right, position);
        }

        return left;
    }

    private Expression ParseRelationalExpression()
    {
        Expression left = ParseAdditiveExpression();
        return ParseRelationalTail(left);
    }

    private Expression ParseRelationalTail(Expression left)
    {
        while (_current.Type is TokenType.Less or TokenType.LessOrEqual or TokenType.Greater or TokenType.GreaterOrEqual)
        {
            SourcePosition position = CurrentPosition;
            BinaryOperator op = _current.Type switch
            {
                TokenType.Less => BinaryOperator.Less,
                TokenType.LessOrEqual => BinaryOperator.LessOrEqual,
                TokenType.Greater => BinaryOperator.Greater,
                TokenType.GreaterOrEqual => BinaryOperator.GreaterOrEqual,
                _ => throw CreateSyntaxError($"Unexpected relational operator '{_current.Lexeme}'"),
            };
            Advance();
            Expression right = ParseAdditiveExpression();
            left = new BinaryExpression(left, op, right, position);
        }

        return left;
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
            SourcePosition position = CurrentPosition;
            BinaryOperator op = _current.Type == TokenType.Plus
                ? BinaryOperator.Add
                : BinaryOperator.Subtract;
            Advance();
            Expression right = ParseMultiplicativeExpression();
            left = new BinaryExpression(left, op, right, position);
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
        while (_current.Type is TokenType.Multiply or TokenType.Divide or TokenType.Modulo)
        {
            SourcePosition position = CurrentPosition;
            BinaryOperator op = _current.Type switch
            {
                TokenType.Multiply => BinaryOperator.Multiply,
                TokenType.Divide => BinaryOperator.Divide,
                TokenType.Modulo => BinaryOperator.Modulo,
                _ => throw CreateSyntaxError($"Unexpected multiplicative operator '{_current.Lexeme}'"),
            };
            Advance();
            Expression right = ParseUnaryExpression();
            left = new BinaryExpression(left, op, right, position);
        }

        return left;
    }

    private Expression ParseUnaryExpression()
    {
        if (_current.Type is TokenType.Plus or TokenType.Minus or TokenType.Not)
        {
            SourcePosition position = CurrentPosition;
            UnaryOperator op = _current.Type switch
            {
                TokenType.Plus => UnaryOperator.Plus,
                TokenType.Minus => UnaryOperator.Minus,
                TokenType.Not => UnaryOperator.Not,
                _ => throw CreateSyntaxError($"Unexpected unary operator '{_current.Lexeme}'"),
            };
            Advance();
            return new UnaryExpression(op, ParseUnaryExpression(), position);
        }

        return ParsePrimaryExpression();
    }

    private Expression ParsePrimaryExpression()
    {
        SourcePosition position = CurrentPosition;

        if (_current.Type == TokenType.IntegerLiteral)
        {
            int value = int.Parse(_current.Lexeme, CultureInfo.InvariantCulture);
            Advance();
            return new IntegerLiteralExpression(value, position);
        }

        if (_current.Type == TokenType.DoubleLiteral)
        {
            double value = double.Parse(_current.Lexeme, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
            Advance();
            return new DoubleLiteralExpression(value, position);
        }

        if (_current.Type is TokenType.True or TokenType.False)
        {
            bool value = _current.Type == TokenType.True;
            Advance();
            return new BooleanLiteralExpression(value, position);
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
            return ParseIdentifierPrimaryTail(name, position);
        }

        throw CreateSyntaxError($"Unexpected token '{_current.Lexeme}' ({_current.Type})");
    }

    private Expression ParseIdentifierPrimaryTail(string name, SourcePosition position)
    {
        if (_current.Type == TokenType.LeftParen)
        {
            Advance();
            List<Expression> arguments = ParseArgumentList();
            Match(TokenType.RightParen);
            return new CallExpression(name, arguments, position);
        }

        return new VariableExpression(name, position);
    }

    private List<Expression> ParseArgumentList()
    {
        List<Expression> arguments = [];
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
            throw CreateSyntaxError($"Expected {expected}, got {_current.Type} ('{_current.Lexeme}')");
        }

        Advance();
    }

    private string MatchIdentifier()
    {
        if (_current.Type != TokenType.Identifier)
        {
            throw CreateSyntaxError($"Expected Identifier, got {_current.Type} ('{_current.Lexeme}')");
        }

        string name = _current.Lexeme;
        Advance();
        return name;
    }

    private ParserException CreateSyntaxError(string message)
    {
        return new ParserException(message, _current.Line, _current.Column);
    }

    private void Advance()
    {
        _current = _lexer.ReadToken();
    }
}