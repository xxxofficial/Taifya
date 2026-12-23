using System.Globalization;
using System.Text;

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
        { "double", TokenType.Double },
        { "bool", TokenType.Bool },
        { "string", TokenType.String },
        { "void", TokenType.Void },
        { "return", TokenType.Return },
        { "if", TokenType.If },
        { "else", TokenType.Else },
        { "while", TokenType.While },
        { "for", TokenType.For },
        { "break", TokenType.Break },
        { "continue", TokenType.Continue },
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
        SkipWhitespaceAndComments();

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

        if (_text[_pos] == '"')
        {
            return ReadString(startLine, startColumn);
        }

        return ReadOperatorOrPunctuation(startLine, startColumn);
    }

    private void SkipWhitespaceAndComments()
    {
        while (_pos < _text.Length)
        {
            if (IsWhitespace(_text[_pos]))
            {
                Advance();
            }
            else if (_text[_pos] == '/' && _pos + 1 < _text.Length && _text[_pos + 1] == '*')
            {
                SkipComment();
            }
            else
            {
                break;
            }
        }
    }

    private void SkipComment()
    {
        int startLine = _line;
        int startColumn = _column;

        Advance();
        Advance();

        while (_pos < _text.Length)
        {
            if (_text[_pos] == '*' && _pos + 1 < _text.Length && _text[_pos + 1] == '/')
            {
                Advance();
                Advance();
                return;
            }

            Advance();
        }

        throw new LexerException("Unterminated comment", startLine, startColumn);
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

    private Token ReadNumber(int startLine, int startColumn)
    {
        int start = _pos;

        while (_pos < _text.Length && char.IsAsciiDigit(_text[_pos]))
        {
            Advance();
        }

        bool isDouble = false;
        if (_pos < _text.Length && _text[_pos] == '.')
        {
            isDouble = true;
            Advance();
            int fractionStart = _pos;

            while (_pos < _text.Length && char.IsAsciiDigit(_text[_pos]))
            {
                Advance();
            }

            if (_pos == fractionStart)
            {
                throw new LexerException("Invalid number literal", startLine, startColumn);
            }
        }

        if (_pos < _text.Length && (IsIdentifierPart(_text[_pos]) || _text[_pos] == '.'))
        {
            throw new LexerException("Invalid number literal", startLine, startColumn);
        }

        string lexeme = _text[start.._pos];
        int dotIndex = lexeme.IndexOf('.', StringComparison.Ordinal);
        int integerPartLength = dotIndex >= 0 ? dotIndex : lexeme.Length;
        if (integerPartLength > 1 && lexeme[0] == '0')
        {
            string kind = isDouble ? "double" : "integer";
            throw new LexerException($"Leading zero in {kind} literal '{lexeme}'", startLine, startColumn);
        }

        if (isDouble)
        {
            if (!double.TryParse(lexeme, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double value)
                || !double.IsFinite(value))
            {
                throw new LexerException($"Double literal overflow '{lexeme}'", startLine, startColumn);
            }

            return new Token(TokenType.DoubleLiteral, lexeme, startLine, startColumn);
        }

        if (!int.TryParse(lexeme, CultureInfo.InvariantCulture, out _))
        {
            throw new LexerException($"Integer literal overflow '{lexeme}'", startLine, startColumn);
        }

        return new Token(TokenType.IntegerLiteral, lexeme, startLine, startColumn);
    }

    private Token ReadString(int startLine, int startColumn)
    {
        Advance();
        StringBuilder value = new StringBuilder();

        while (_pos < _text.Length && _text[_pos] != '"')
        {
            char current = _text[_pos];

            if (current == '\n' || current == '\r')
            {
                throw new LexerException("Unescaped newline in string literal", _line, _column);
            }

            if (current == '\\')
            {
                Advance();
                if (_pos >= _text.Length)
                {
                    throw new LexerException("Unterminated string literal", startLine, startColumn);
                }

                value.Append(DecodeEscape(_text[_pos], _line, _column));
                Advance();
            }
            else
            {
                value.Append(current);
                Advance();
            }
        }

        if (_pos >= _text.Length)
        {
            throw new LexerException("Unterminated string literal", startLine, startColumn);
        }

        Advance();
        return new Token(TokenType.StringLiteral, value.ToString(), startLine, startColumn);
    }

    private Token ReadOperatorOrPunctuation(int startLine, int startColumn)
    {
        char current = _text[_pos];
        Advance();

        switch (current)
        {
            case '=':
                if (Match('='))
                {
                    return new Token(TokenType.Equal, "==", startLine, startColumn);
                }

                return new Token(TokenType.Assign, "=", startLine, startColumn);

            case '!':
                if (Match('='))
                {
                    return new Token(TokenType.NotEqual, "!=", startLine, startColumn);
                }

                return new Token(TokenType.Not, "!", startLine, startColumn);

            case '<':
                if (Match('='))
                {
                    return new Token(TokenType.LessOrEqual, "<=", startLine, startColumn);
                }

                return new Token(TokenType.Less, "<", startLine, startColumn);

            case '>':
                if (Match('='))
                {
                    return new Token(TokenType.GreaterOrEqual, ">=", startLine, startColumn);
                }

                return new Token(TokenType.Greater, ">", startLine, startColumn);

            case '-':
                if (Match('>'))
                {
                    return new Token(TokenType.Arrow, "->", startLine, startColumn);
                }

                return new Token(TokenType.Minus, "-", startLine, startColumn);

            case '&':
                if (Match('&'))
                {
                    return new Token(TokenType.And, "&&", startLine, startColumn);
                }

                throw new LexerException("Unexpected character '&'", startLine, startColumn);

            case '|':
                if (Match('|'))
                {
                    return new Token(TokenType.Or, "||", startLine, startColumn);
                }

                throw new LexerException("Unexpected character '|'", startLine, startColumn);

            case '^':
                return new Token(TokenType.Xor, "^", startLine, startColumn);
            case '+':
                return new Token(TokenType.Plus, "+", startLine, startColumn);
            case '*':
                return new Token(TokenType.Multiply, "*", startLine, startColumn);
            case '/':
                return new Token(TokenType.Divide, "/", startLine, startColumn);
            case '%':
                return new Token(TokenType.Modulo, "%", startLine, startColumn);
            case '.':
                return new Token(TokenType.Dot, ".", startLine, startColumn);
            case '[':
                return new Token(TokenType.LeftBracket, "[", startLine, startColumn);
            case ']':
                return new Token(TokenType.RightBracket, "]", startLine, startColumn);
            case '(':
                return new Token(TokenType.LeftParen, "(", startLine, startColumn);
            case ')':
                return new Token(TokenType.RightParen, ")", startLine, startColumn);
            case '{':
                return new Token(TokenType.LeftBrace, "{", startLine, startColumn);
            case '}':
                return new Token(TokenType.RightBrace, "}", startLine, startColumn);
            case ',':
                return new Token(TokenType.Comma, ",", startLine, startColumn);
            case ';':
                return new Token(TokenType.Semicolon, ";", startLine, startColumn);
            default:
                throw new LexerException($"Unexpected character '{current}'", startLine, startColumn);
        }
    }

    private bool Match(char expected)
    {
        if (_pos < _text.Length && _text[_pos] == expected)
        {
            Advance();
            return true;
        }

        return false;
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

    private static char DecodeEscape(char escaped, int line, int column)
    {
        return escaped switch
        {
            'n' => '\n',
            '"' => '"',
            '\'' => '\'',
            '0' => '\0',
            't' => '\t',
            '\\' => '\\',
            'r' => '\r',
            'f' => '\f',
            'a' => '\a',
            _ => throw new LexerException($"Invalid escape sequence '\\{escaped}'", line, column),
        };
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