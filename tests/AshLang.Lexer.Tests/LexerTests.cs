namespace AshLang.Lexer.Tests;

using AshLang.Lexer;

public class LexerTests
{
    [Fact]
    public void ReadToken_ReadsValidIdentifiers()
    {
        Lexer lexer = new Lexer("Wed_9 Dec h");

        Assert.Equal(new Token(TokenType.Identifier, "Wed_9"), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "Dec"), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "h"), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, ""), lexer.ReadToken());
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

        Assert.Equal(new Token(TokenType.Identifier, "a"), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "b"), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "c"), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "d"), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "e"), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.Identifier, "f"), lexer.ReadToken());
        Assert.Equal(new Token(TokenType.EndOfFile, ""), lexer.ReadToken());
    }
}