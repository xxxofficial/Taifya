namespace AshLang.Lexer;

public class Lexer
{
    private readonly string _text;
    private int _pos;

    public Lexer(string text)
    {
        _text = text;
        _pos = 0;
    }

    public Token ReadToken()
    {
        while (_pos < _text.Length && IsWhitespace(_text[_pos]))
        {
            _pos++;
        }

        if (_pos >= _text.Length)
        {
            return new Token(TokenType.EndOfFile, "");
        }

        if (char.IsAsciiLetter(_text[_pos]))
        {
            return ReadIdentifier();
        }

        throw new InvalidOperationException($"Unexpected character: {_text[_pos]}");
    }

    private Token ReadIdentifier()
    {
        int start = _pos;
        _pos++;

        while (_pos < _text.Length && IsIdentifierPart(_text[_pos]))
        {
            _pos++;
        }

        return new Token(TokenType.Identifier, _text[start.._pos]);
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