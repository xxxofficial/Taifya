namespace AshLang.Lexer.Tests;

using AshLang.Lexer;

public class LexerTests
{
    [Fact]
    public void ReadToken_ReadsValidIdentifiers()
    {
        Lexer lexer = new Lexer("Wed_9 Dec h");

        Assert.Equal(new Token(TokenType.Identifier, "Wed_9", 1, 1), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "Dec", 1, 7), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "h", 1, 11), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, "", 1, 12), lexer.ReadToken());
    }

    [Fact]
    public void ReadToken_IdentifierStartingWithUnderscore_Throws()
    {
        Lexer lexer = new Lexer("_badName");
        Assert.Throws<InvalidOperationException>(() => lexer.ReadToken());
    }

    [Fact]
    public void ReadToken_SkipsAllWhitespaceCharacters()
    {
        Lexer lexer = new Lexer("a b\tc\nd\re\ff");

        Assert.Equal(new Token(TokenType.Identifier, "a", 1, 1), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "b", 1, 3), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "c", 1, 5), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "d", 2, 1), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "e", 2, 3), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "f", 2, 5), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, "", 2, 6), lexer.ReadToken());
    }

    [Fact]
    public void ReadToken_TracksLineAndColumnAcrossLineBreaks()
    {
        Lexer lexer = new Lexer("last\n  of\r\nus");

        Assert.Equal(new Token(TokenType.Identifier, "last", 1, 1), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "of", 2, 3), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "us", 3, 1), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, "", 3, 3), lexer.ReadToken());
    }

    [Theory]
    [InlineData("func", TokenType.Func)]
    [InlineData("class", TokenType.Class)]
    [InlineData("extends", TokenType.Extends)]
    [InlineData("public", TokenType.Public)]
    [InlineData("private", TokenType.Private)]
    [InlineData("int", TokenType.Int)]
    [InlineData("bool", TokenType.Bool)]
    [InlineData("string", TokenType.String)]
    [InlineData("void", TokenType.Void)]
    [InlineData("return", TokenType.Return)]
    [InlineData("if", TokenType.If)]
    [InlineData("else", TokenType.Else)]
    [InlineData("while", TokenType.While)]
    [InlineData("for", TokenType.For)]
    [InlineData("in", TokenType.In)]
    [InlineData("true", TokenType.True)]
    [InlineData("false", TokenType.False)]
    [InlineData("null", TokenType.Null)]
    [InlineData("new", TokenType.New)]
    [InlineData("this", TokenType.This)]
    public void ReadToken_ReadsKeywords(string input, TokenType expectedType)
    {
        Lexer lexer = new Lexer(input);

        Assert.Equal(new Token(expectedType, input, 1, 1), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, "", 1, input.Length + 1), lexer.ReadToken());
    }

    [Fact]
    public void ReadToken_KeywordsAreCaseSensitiveAndWholeWords()
    {
        Lexer lexer = new Lexer("Class INT function print");

        Assert.Equal(new Token(TokenType.Identifier, "Class", 1, 1), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "INT", 1, 7), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "function", 1, 11), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "print", 1, 20), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, "", 1, 25), lexer.ReadToken());
    }

    [Fact]
    public void ReadToken_ReadsValidIntegers()
    {
        Lexer lexer = new Lexer("0 42 2147483647");

        Assert.Equal(new Token(TokenType.IntegerLiteral, "0", 1, 1), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.IntegerLiteral, "42", 1, 3), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.IntegerLiteral, "2147483647", 1, 6), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, "", 1, 16), lexer.ReadToken());
    }

    [Theory]
    [InlineData("00")]
    [InlineData("01")]
    [InlineData("007")]
    public void ReadToken_IntegerWithLeadingZero_Throws(string input)
    {
        Lexer lexer = new Lexer(input);
        Assert.Throws<InvalidOperationException>(() => lexer.ReadToken());
    }

    [Theory]
    [InlineData("2147483648")]
    [InlineData("999999999999")]
    public void ReadToken_IntegerOverflow_Throws(string input)
    {
        Lexer lexer = new Lexer(input);
        Assert.Throws<InvalidOperationException>(() => lexer.ReadToken());
    }
}