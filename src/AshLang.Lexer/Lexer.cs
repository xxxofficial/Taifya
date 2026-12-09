namespace AshLang.Lexer;

public class Lexer
{
    private static readonly Dictionary<string, TokenType> Keywords = new Dictionary<string, TokenType>
    {
        { "func", TokenType.Func },
        { "class", TokenType.Class },
        { "extends", TokenType.Extends },
        { "public", TokenType.Public },
        { "private", TokenType.Private },
        { "int", TokenType.Int },
        { "bool", TokenType.Bool },
        { "string", TokenType.String },
        { "void", TokenType.Void },
        { "return", TokenType.Return },
        { "if", TokenType.If },
        { "else", TokenType.Else },
        { "while", TokenType.While },
        { "for", TokenType.For },
        { "in", TokenType.In },
        { "true", TokenType.True },
        { "false", TokenType.False },
        { "null", TokenType.Null },
        { "new", TokenType.New },
        { "this", TokenType.This },
    };

    private readonly string _text;
    private int _pos;
    private int _line;
    private int _column;

    public Lexer(string text)
    {
        _text = text;
        _pos = 0;
        _line = 1;
        _column = 1;
    }

    public Token ReadToken()
    {
        while (_pos < _text.Length && IsWhitespace(_text[_pos]))
        {
            Advance();
        }

        int startLine = _line;
        int startColumn = _column;

        if (_pos >= _text.Length)
        {
            return new Token(TokenType.EndOfFile, "", startLine, startColumn);
        }

        if (char.IsAsciiLetter(_text[_pos]))
        {
            return ReadIdentifier(startLine, startColumn);
        }

        if (char.IsAsciiDigit(_text[_pos]))
        {
            return ReadNumber(startLine, startColumn);
        }

        throw new InvalidOperationException($"Unexpected character '{_text[_pos]}' at {startLine}:{startColumn}");
    }

    private Token ReadNumber(int startLine, int startColumn)
    {
        int start = _pos;

        while (_pos < _text.Length && char.IsAsciiDigit(_text[_pos]))
        {
            Advance();
        }

        string lexeme = _text[start.._pos];
        if (lexeme.Length > 1 && lexeme[0] == '0')
        {
            throw new InvalidOperationException($"Leading zero in integer literal '{lexeme}' at {startLine}:{startColumn}");
        }

        if (!int.TryParse(lexeme, out _))
        {
            throw new InvalidOperationException($"Integer literal overflow '{lexeme}' at {startLine}:{startColumn}");
        }

        return new Token(TokenType.IntegerLiteral, lexeme, startLine, startColumn);
    }

    private Token ReadIdentifier(int startLine, int startColumn)
    {
        int start = _pos;
        Advance();

        while (_pos < _text.Length && IsIdentifierPart(_text[_pos]))
        {
            Advance();
        }

        string lexeme = _text[start.._pos];
        if (Keywords.TryGetValue(lexeme, out TokenType keywordType))
        {
            return new Token(keywordType, lexeme, startLine, startColumn);
        }

        return new Token(TokenType.Identifier, lexeme, startLine, startColumn);
    }

    private void Advance()
    {
        if (_text[_pos] == '\n')
        {
            _line++;
            _column = 1;
        }
        else
        {
            _column++;
        }

        _pos++;
    }

    private static bool IsIdentifierPart(char c)
    {
        return char.IsAsciiLetterOrDigit(c) || c == '_';
    }

    private static bool IsWhitespace(char c)
    {
        return c == ' ' || c == '\t' || c == '\n' || c == '\r' || c == '\f';
    }
}