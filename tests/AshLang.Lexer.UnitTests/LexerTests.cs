namespace AshLang.Lexer.UnitTests;

public class LexerTests
{
    [Theory]
    [MemberData(nameof(GetIdentifiersAndKeywordsData))]
    [MemberData(nameof(GetLiteralsData))]
    [MemberData(nameof(GetWhitespacesAndCommentsData))]
    [MemberData(nameof(GetOperatorsAndPunctuationData))]
    [MemberData(nameof(GetProgramSnippetsData))]
    public void ReadToken_ValidInput_ReturnsExpectedTokens(string code, List<Token> expected)
    {
        List<Token> actual = Tokenize(code);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(GetInvalidInputData))]
    public void ReadToken_InvalidInput_ThrowsLexerException(
        string code,
        string expectedMessage,
        int expectedLine,
        int expectedColumn)
    {
        LexerException exception = Assert.Throws<LexerException>(() => Tokenize(code));

        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal(expectedLine, exception.Line);
        Assert.Equal(expectedColumn, exception.Column);
    }

    [Fact]
    public void ReadToken_AfterEndOfFile_ReturnsEndOfFile()
    {
        Lexer lexer = new Lexer("x");

        Assert.Equal(new Token(TokenType.Identifier, "x", 1, 1), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, "", 1, 2), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, "", 1, 2), lexer.ReadToken());
    }

    public static TheoryData<string, List<Token>> GetIdentifiersAndKeywordsData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "Wed_9 Dec h Worker_",
                [
                    new Token(TokenType.Identifier, "Wed_9", 1, 1),
                    new Token(TokenType.Identifier, "Dec", 1, 7),
                    new Token(TokenType.Identifier, "h", 1, 11),
                    new Token(TokenType.Identifier, "Worker_", 1, 13),
                    new Token(TokenType.EndOfFile, "", 1, 20),
                ]
            },
            {
                "String BOOL intValue",
                [
                    new Token(TokenType.Identifier, "String", 1, 1),
                    new Token(TokenType.Identifier, "BOOL", 1, 8),
                    new Token(TokenType.Identifier, "intValue", 1, 13),
                    new Token(TokenType.EndOfFile, "", 1, 21),
                ]
            },
            {
                "maz print readInt readString toInt toString",
                [
                    new Token(TokenType.Identifier, "maz", 1, 1),
                    new Token(TokenType.Identifier, "print", 1, 5),
                    new Token(TokenType.Identifier, "readInt", 1, 11),
                    new Token(TokenType.Identifier, "readString", 1, 19),
                    new Token(TokenType.Identifier, "toInt", 1, 30),
                    new Token(TokenType.Identifier, "toString", 1, 36),
                    new Token(TokenType.EndOfFile, "", 1, 44),
                ]
            },
            {
                "func class extends public private int bool string void return",
                [
                    new Token(TokenType.Func, "func", 1, 1),
                    new Token(TokenType.Class, "class", 1, 6),
                    new Token(TokenType.Extends, "extends", 1, 12),
                    new Token(TokenType.Public, "public", 1, 20),
                    new Token(TokenType.Private, "private", 1, 27),
                    new Token(TokenType.Int, "int", 1, 35),
                    new Token(TokenType.Bool, "bool", 1, 39),
                    new Token(TokenType.String, "string", 1, 44),
                    new Token(TokenType.Void, "void", 1, 51),
                    new Token(TokenType.Return, "return", 1, 56),
                    new Token(TokenType.EndOfFile, "", 1, 62),
                ]
            },
            {
                "if else while for break continue in true false null new this double",
                [
                    new Token(TokenType.If, "if", 1, 1),
                    new Token(TokenType.Else, "else", 1, 4),
                    new Token(TokenType.While, "while", 1, 9),
                    new Token(TokenType.For, "for", 1, 15),
                    new Token(TokenType.Break, "break", 1, 19),
                    new Token(TokenType.Continue, "continue", 1, 25),
                    new Token(TokenType.In, "in", 1, 34),
                    new Token(TokenType.True, "true", 1, 37),
                    new Token(TokenType.False, "false", 1, 42),
                    new Token(TokenType.Null, "null", 1, 48),
                    new Token(TokenType.New, "new", 1, 53),
                    new Token(TokenType.This, "this", 1, 57),
                    new Token(TokenType.Double, "double", 1, 62),
                    new Token(TokenType.EndOfFile, "", 1, 68),
                ]
            },
        };
    }

    public static TheoryData<string, List<Token>> GetLiteralsData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "0 1 100 2147483647",
                [
                    new Token(TokenType.IntegerLiteral, "0", 1, 1),
                    new Token(TokenType.IntegerLiteral, "1", 1, 3),
                    new Token(TokenType.IntegerLiteral, "100", 1, 5),
                    new Token(TokenType.IntegerLiteral, "2147483647", 1, 9),
                    new Token(TokenType.EndOfFile, "", 1, 19),
                ]
            },
            {
                "0.0 0.5 3.14 120.75",
                [
                    new Token(TokenType.DoubleLiteral, "0.0", 1, 1),
                    new Token(TokenType.DoubleLiteral, "0.5", 1, 5),
                    new Token(TokenType.DoubleLiteral, "3.14", 1, 9),
                    new Token(TokenType.DoubleLiteral, "120.75", 1, 14),
                    new Token(TokenType.EndOfFile, "", 1, 20),
                ]
            },
            {
                "\"\" \"TLOU_Elli\"",
                [
                    new Token(TokenType.StringLiteral, "", 1, 1),
                    new Token(TokenType.StringLiteral, "TLOU_Elli", 1, 4),
                    new Token(TokenType.EndOfFile, "", 1, 15),
                ]
            },
            {
                "\"Привет\"+\"мир\"",
                [
                    new Token(TokenType.StringLiteral, "Привет", 1, 1),
                    new Token(TokenType.Plus, "+", 1, 9),
                    new Token(TokenType.StringLiteral, "мир", 1, 10),
                    new Token(TokenType.EndOfFile, "", 1, 15),
                ]
            },
            {
                "\"\\n\\\"\\'\\0\\t\\\\\\r\\f\\a\"",
                [
                    new Token(TokenType.StringLiteral, "\n\"'\0\t\\\r\f\a", 1, 1),
                    new Token(TokenType.EndOfFile, "", 1, 21),
                ]
            },
        };
    }

    public static TheoryData<string, List<Token>> GetWhitespacesAndCommentsData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "",
                [
                    new Token(TokenType.EndOfFile, "", 1, 1),
                ]
            },
            {
                "  \t\r\n\f ",
                [
                    new Token(TokenType.EndOfFile, "", 2, 3),
                ]
            },
            {
                "a b\tc\nd\re\ff",
                [
                    new Token(TokenType.Identifier, "a", 1, 1),
                    new Token(TokenType.Identifier, "b", 1, 3),
                    new Token(TokenType.Identifier, "c", 1, 5),
                    new Token(TokenType.Identifier, "d", 2, 1),
                    new Token(TokenType.Identifier, "e", 2, 3),
                    new Token(TokenType.Identifier, "f", 2, 5),
                    new Token(TokenType.EndOfFile, "", 2, 6),
                ]
            },
            {
                "last\n  of\r\nus",
                [
                    new Token(TokenType.Identifier, "last", 1, 1),
                    new Token(TokenType.Identifier, "of", 2, 3),
                    new Token(TokenType.Identifier, "us", 3, 1),
                    new Token(TokenType.EndOfFile, "", 3, 3),
                ]
            },
            {
                "/* first */ a\n/* line 2\nline 3 */  b/*c1*//*c2*/c",
                [
                    new Token(TokenType.Identifier, "a", 1, 13),
                    new Token(TokenType.Identifier, "b", 3, 12),
                    new Token(TokenType.Identifier, "c", 3, 25),
                    new Token(TokenType.EndOfFile, "", 3, 26),
                ]
            },
            {
                "/**/ /*** a ** b ***/ /* /* */ x",
                [
                    new Token(TokenType.Identifier, "x", 1, 32),
                    new Token(TokenType.EndOfFile, "", 1, 33),
                ]
            },
            {
                "/* привет */ x",
                [
                    new Token(TokenType.Identifier, "x", 1, 14),
                    new Token(TokenType.EndOfFile, "", 1, 15),
                ]
            },
            {
                "/* only comment */",
                [
                    new Token(TokenType.EndOfFile, "", 1, 19),
                ]
            },
        };
    }

    public static TheoryData<string, List<Token>> GetOperatorsAndPunctuationData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "= == != < <= > >= && || ^ !",
                [
                    new Token(TokenType.Assign, "=", 1, 1),
                    new Token(TokenType.Equal, "==", 1, 3),
                    new Token(TokenType.NotEqual, "!=", 1, 6),
                    new Token(TokenType.Less, "<", 1, 9),
                    new Token(TokenType.LessOrEqual, "<=", 1, 11),
                    new Token(TokenType.Greater, ">", 1, 14),
                    new Token(TokenType.GreaterOrEqual, ">=", 1, 16),
                    new Token(TokenType.And, "&&", 1, 19),
                    new Token(TokenType.Or, "||", 1, 22),
                    new Token(TokenType.Xor, "^", 1, 25),
                    new Token(TokenType.Not, "!", 1, 27),
                    new Token(TokenType.EndOfFile, "", 1, 28),
                ]
            },
            {
                "+ - * / % . [ ] ( ) { } , ; ->",
                [
                    new Token(TokenType.Plus, "+", 1, 1),
                    new Token(TokenType.Minus, "-", 1, 3),
                    new Token(TokenType.Multiply, "*", 1, 5),
                    new Token(TokenType.Divide, "/", 1, 7),
                    new Token(TokenType.Modulo, "%", 1, 9),
                    new Token(TokenType.Dot, ".", 1, 11),
                    new Token(TokenType.LeftBracket, "[", 1, 13),
                    new Token(TokenType.RightBracket, "]", 1, 15),
                    new Token(TokenType.LeftParen, "(", 1, 17),
                    new Token(TokenType.RightParen, ")", 1, 19),
                    new Token(TokenType.LeftBrace, "{", 1, 21),
                    new Token(TokenType.RightBrace, "}", 1, 23),
                    new Token(TokenType.Comma, ",", 1, 25),
                    new Token(TokenType.Semicolon, ";", 1, 27),
                    new Token(TokenType.Arrow, "->", 1, 29),
                    new Token(TokenType.EndOfFile, "", 1, 31),
                ]
            },
            {
                "===!=<=>=-1->a/b",
                [
                    new Token(TokenType.Equal, "==", 1, 1),
                    new Token(TokenType.Assign, "=", 1, 3),
                    new Token(TokenType.NotEqual, "!=", 1, 4),
                    new Token(TokenType.LessOrEqual, "<=", 1, 6),
                    new Token(TokenType.GreaterOrEqual, ">=", 1, 8),
                    new Token(TokenType.Minus, "-", 1, 10),
                    new Token(TokenType.IntegerLiteral, "1", 1, 11),
                    new Token(TokenType.Arrow, "->", 1, 12),
                    new Token(TokenType.Identifier, "a", 1, 14),
                    new Token(TokenType.Divide, "/", 1, 15),
                    new Token(TokenType.Identifier, "b", 1, 16),
                    new Token(TokenType.EndOfFile, "", 1, 17),
                ]
            },
            {
                "a/",
                [
                    new Token(TokenType.Identifier, "a", 1, 1),
                    new Token(TokenType.Divide, "/", 1, 2),
                    new Token(TokenType.EndOfFile, "", 1, 3),
                ]
            },
            {
                "a-",
                [
                    new Token(TokenType.Identifier, "a", 1, 1),
                    new Token(TokenType.Minus, "-", 1, 2),
                    new Token(TokenType.EndOfFile, "", 1, 3),
                ]
            },
        };
    }

    public static TheoryData<string, List<Token>> GetProgramSnippetsData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "func add(int a, int b) -> int {\n    /* sum */\n    return a + b;\n}",
                [
                    new Token(TokenType.Func, "func", 1, 1),
                    new Token(TokenType.Identifier, "add", 1, 6),
                    new Token(TokenType.LeftParen, "(", 1, 9),
                    new Token(TokenType.Int, "int", 1, 10),
                    new Token(TokenType.Identifier, "a", 1, 14),
                    new Token(TokenType.Comma, ",", 1, 15),
                    new Token(TokenType.Int, "int", 1, 17),
                    new Token(TokenType.Identifier, "b", 1, 21),
                    new Token(TokenType.RightParen, ")", 1, 22),
                    new Token(TokenType.Arrow, "->", 1, 24),
                    new Token(TokenType.Int, "int", 1, 27),
                    new Token(TokenType.LeftBrace, "{", 1, 31),
                    new Token(TokenType.Return, "return", 3, 5),
                    new Token(TokenType.Identifier, "a", 3, 12),
                    new Token(TokenType.Plus, "+", 3, 14),
                    new Token(TokenType.Identifier, "b", 3, 16),
                    new Token(TokenType.Semicolon, ";", 3, 17),
                    new Token(TokenType.RightBrace, "}", 4, 1),
                    new Token(TokenType.EndOfFile, "", 4, 2),
                ]
            },
        };
    }

    public static TheoryData<string, string, int, int> GetInvalidInputData()
    {
        return new TheoryData<string, string, int, int>
        {
            { "_badName", "Unexpected character '_' at 1:1", 1, 1 },
            { "привет", "Unexpected character 'п' at 1:1", 1, 1 },
            { "01", "Leading zero in integer literal '01' at 1:1", 1, 1 },
            { "01.5", "Leading zero in double literal '01.5' at 1:1", 1, 1 },
            { "2147483648", "Integer literal overflow '2147483648' at 1:1", 1, 1 },
            { "1.", "Invalid number literal at 1:1", 1, 1 },
            { "1.2.3", "Invalid number literal at 1:1", 1, 1 },
            { "1.5a", "Invalid number literal at 1:1", 1, 1 },
            { "0x12", "Invalid number literal at 1:1", 1, 1 },
            { "12_3", "Invalid number literal at 1:1", 1, 1 },
            { "\"unterminated", "Unterminated string literal at 1:1", 1, 1 },
            { "\"\\", "Unterminated string literal at 1:1", 1, 1 },
            { "\"line1\nline2\"", "Unescaped newline in string literal at 1:7", 1, 7 },
            { "\"line1\rline2\"", "Unescaped newline in string literal at 1:7", 1, 7 },
            { "\"bad\\xescape\"", "Invalid escape sequence '\\x' at 1:6", 1, 6 },
            { "/*/", "Unterminated comment at 1:1", 1, 1 },
            { "/* almost *", "Unterminated comment at 1:1", 1, 1 },
            { "int x = 1;\n  /* unclosed", "Unterminated comment at 2:3", 2, 3 },
            { "&", "Unexpected character '&' at 1:1", 1, 1 },
            { "a & b", "Unexpected character '&' at 1:3", 1, 3 },
            { "|", "Unexpected character '|' at 1:1", 1, 1 },
            { "a | b", "Unexpected character '|' at 1:3", 1, 3 },
            { "@", "Unexpected character '@' at 1:1", 1, 1 },
        };
    }

    private static List<Token> Tokenize(string code)
    {
        List<Token> tokens = [];
        Lexer lexer = new Lexer(code);
        Token token;

        do
        {
            token = lexer.ReadToken();
            tokens.Add(token);
        }
        while (token.Type != TokenType.EndOfFile);

        return tokens;
    }
}