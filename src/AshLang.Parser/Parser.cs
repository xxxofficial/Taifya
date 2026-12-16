using System.Globalization;

using AshLang.Lexer;

using AshLexer = AshLang.Lexer.Lexer;

namespace AshLang.Parser;

public class Parser
{
    private readonly AshLexer _lexer;
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private Token _current;

    public Parser(string code, TextReader? input = null, TextWriter? output = null)
    {
        _lexer = new AshLexer(code);
        _input = input ?? Console.In;
        _output = output ?? Console.Out;
        _current = _lexer.ReadToken();
    }

    public int ParseProgram()
    {
        int exitCode = ParseMazFunctionDeclaration();
        Match(TokenType.EndOfFile);
        return exitCode;
    }

    private int ParseMazFunctionDeclaration()
    {
        Match(TokenType.Func);
        MatchIdentifier("maz");
        Match(TokenType.LeftParen);
        Match(TokenType.RightParen);
        Match(TokenType.Arrow);
        Match(TokenType.Int);
        return ParseBlock();
    }

    private int ParseBlock()
    {
        Match(TokenType.LeftBrace);

        while (_current.Type != TokenType.Return
            && _current.Type != TokenType.RightBrace
            && _current.Type != TokenType.EndOfFile)
        {
            ParseStatement();
        }

        int exitCode = ParseReturnStatement();
        Match(TokenType.RightBrace);
        return exitCode;
    }

    private void ParseStatement()
    {
        if (_current.Type == TokenType.Identifier && _current.Lexeme == "print")
        {
            ParsePrintStatement();
            return;
        }

        ParseExpressionStatement();
    }

    private void ParsePrintStatement()
    {
        MatchIdentifier("print");
        Match(TokenType.LeftParen);
        int value = ParseExpression();
        Match(TokenType.RightParen);
        Match(TokenType.Semicolon);
        _output.WriteLine(value.ToString(CultureInfo.InvariantCulture));
    }

    private void ParseExpressionStatement()
    {
        _ = ParseExpression();
        Match(TokenType.Semicolon);
    }

    private int ParseReturnStatement()
    {
        Match(TokenType.Return);
        int value = ParseExpression();
        Match(TokenType.Semicolon);
        return value;
    }

    private int ParseExpression()
    {
        return ParseAdditiveExpression();
    }

    private int ParseAdditiveExpression()
    {
        int left = ParseMultiplicativeExpression();
        while (_current.Type is TokenType.Plus or TokenType.Minus)
        {
            TokenType op = _current.Type;
            Advance();
            int right = ParseMultiplicativeExpression();
            left = op == TokenType.Plus ? checked(left + right) : checked(left - right);
        }

        return left;
    }

    private int ParseMultiplicativeExpression()
    {
        int left = ParseUnaryExpression();
        while (_current.Type is TokenType.Multiply or TokenType.Divide)
        {
            TokenType op = _current.Type;
            Advance();
            int right = ParseUnaryExpression();
            left = op == TokenType.Multiply ? checked(left * right) : checked(left / right);
        }

        return left;
    }

    private int ParseUnaryExpression()
    {
        if (_current.Type == TokenType.Plus)
        {
            Advance();
            return ParseUnaryExpression();
        }

        if (_current.Type == TokenType.Minus)
        {
            Advance();
            return checked(-ParseUnaryExpression());
        }

        return ParsePrimaryExpression();
    }

    private int ParsePrimaryExpression()
    {
        if (_current.Type == TokenType.IntegerLiteral)
        {
            int value = int.Parse(_current.Lexeme, CultureInfo.InvariantCulture);
            Advance();
            return value;
        }

        if (_current.Type == TokenType.LeftParen)
        {
            Advance();
            int value = ParseExpression();
            Match(TokenType.RightParen);
            return value;
        }

        if (_current.Type == TokenType.Identifier)
        {
            return ParseBuiltinCall();
        }

        throw new InvalidOperationException(
            $"Unexpected token '{_current.Lexeme}' ({_current.Type}) at {_current.Line}:{_current.Column}");
    }

    private int ParseBuiltinCall()
    {
        string name = _current.Lexeme;

        if (name == "readInt")
        {
            Advance();
            Match(TokenType.LeftParen);
            Match(TokenType.RightParen);
            return ReadInt();
        }

        if (name == "abs")
        {
            Advance();
            Match(TokenType.LeftParen);
            int value = ParseExpression();
            Match(TokenType.RightParen);
            return Math.Abs(value);
        }

        if (name is "min" or "max")
        {
            Advance();
            Match(TokenType.LeftParen);
            int first = ParseExpression();
            Match(TokenType.Comma);
            int second = ParseExpression();
            Match(TokenType.RightParen);
            return name == "min" ? Math.Min(first, second) : Math.Max(first, second);
        }

        throw new InvalidOperationException(
            $"Unexpected identifier '{name}' at {_current.Line}:{_current.Column}");
    }

    private int ReadInt()
    {
        string? line = _input.ReadLine();
        if (line is null)
        {
            throw new EndOfStreamException("Unexpected end of input.");
        }

        if (line.Contains('\0', StringComparison.Ordinal))
        {
            throw new FormatException("Invalid integer input.");
        }

        string trimmed = line.Trim(' ', '\t', '\r', '\n', '\f');
        return int.Parse(trimmed, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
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

    private void MatchIdentifier(string expectedName)
    {
        if (_current.Type != TokenType.Identifier || _current.Lexeme != expectedName)
        {
            throw new InvalidOperationException(
                $"Expected '{expectedName}', got '{_current.Lexeme}' at {_current.Line}:{_current.Column}");
        }

        Advance();
    }

    private void Advance()
    {
        _current = _lexer.ReadToken();
    }
}