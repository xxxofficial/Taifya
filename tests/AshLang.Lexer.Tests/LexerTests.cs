namespace AshLang.Lexer.Tests;

using AshLang.Lexer;

public class SLexerTests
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
    public void ReadToken_InvalidInput_Throws(string code)
    {
        Lexer lexer = new Lexer(code);

        Assert.Throws<InvalidOperationException>(() => lexer.ReadToken());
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
                    new Token(TokenType.EndOfFile, "", 1, 19),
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
                "if else while for in true false null new this",
                [
                    new Token(TokenType.If, "if", 1, 1),
                    new Token(TokenType.Else, "else", 1, 4),
                    new Token(TokenType.While, "while", 1, 9),
                    new Token(TokenType.For, "for", 1, 15),
                    new Token(TokenType.In, "in", 1, 19),
                    new Token(TokenType.True, "true", 1, 22),
                    new Token(TokenType.False, "false", 1, 27),
                    new Token(TokenType.Null, "null", 1, 33),
                    new Token(TokenType.New, "new", 1, 38),
                    new Token(TokenType.This, "this", 1, 42),
                    new Token(TokenType.EndOfFile, "", 1, 46),
                ]
            },
        };
    }

    public static TheoryData<string, List<Token>> GetLiteralsData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "0 1 100",
                [
                    new Token(TokenType.IntegerLiteral, "0", 1, 1),
                    new Token(TokenType.IntegerLiteral, "1", 1, 3),
                    new Token(TokenType.IntegerLiteral, "100", 1, 5),
                    new Token(TokenType.EndOfFile, "", 1, 8),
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
                "+ - * / . [ ] ( ) { } , ; ->",
                [
                    new Token(TokenType.Plus, "+", 1, 1),
                    new Token(TokenType.Minus, "-", 1, 3),
                    new Token(TokenType.Multiply, "*", 1, 5),
                    new Token(TokenType.Divide, "/", 1, 7),
                    new Token(TokenType.Dot, ".", 1, 9),
                    new Token(TokenType.LeftBracket, "[", 1, 11),
                    new Token(TokenType.RightBracket, "]", 1, 13),
                    new Token(TokenType.LeftParen, "(", 1, 15),
                    new Token(TokenType.RightParen, ")", 1, 17),
                    new Token(TokenType.LeftBrace, "{", 1, 19),
                    new Token(TokenType.RightBrace, "}", 1, 21),
                    new Token(TokenType.Comma, ",", 1, 23),
                    new Token(TokenType.Semicolon, ";", 1, 25),
                    new Token(TokenType.Arrow, "->", 1, 27),
                    new Token(TokenType.EndOfFile, "", 1, 29),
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

    public static TheoryData<string> GetInvalidInputData()
    {
        return new TheoryData<string>
        {
            "_badName",
            "01",
            "2147483648",
            "1.5",
            "0x12",
            "\"\\",
            "\"line1\nline2\"",
            "\"line1\rline2\"",
            "\"bad\\xescape\"",
            "/*/",
            "/* almost *",
            "&",
            "|",
            "@",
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