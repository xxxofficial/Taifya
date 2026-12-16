using System.Globalization;

using AshLang.Lexer;

using AshParser = AshLang.Parser.Parser;

namespace AshLang.Parser.UnitTests;

public class ParserTests
{
    public static TheoryData<string> ValidPrograms()
    {
        return new TheoryData<string>
        {
            "func maz() -> int { return 0; }",
            "func maz() -> int { return 0; } /* comment */",
            "func maz ( ) -> int { return 0 ; }",
            "func maz() -> int { 42; return 0; }",
            "func maz() -> int { 42; 15; return 0; }",
            "func maz() -> int { -5; return 0; }",
            "func maz() -> int { +5; return 0; }",
            "func maz() -> int { --5; return 0; }",
        };
    }

    public static TheoryData<string> InvalidPrograms()
    {
        return new TheoryData<string>
        {
            "func main() -> int { return 0; }",
            "void maz() -> int { return 0; }",
            "func Maz() -> int { return 0; }",
            "func maz() int { return 0; }",
            "func maz() -> void { return 0; }",
            "func maz( -> int { return 0; }",
            "func maz() -> int { }",
            "func maz() -> int { print(1); }",
            "func maz() -> int { return 0; ",
            "func maz() -> int { return 0; } 42",
            "",
            "func maz() -> int { 42 return 0; }",
            "func maz() -> int { return 0 }",
            "func maz() -> int { -; return 0; }",
            "func maz() -> int { +; return 0; }",
            "func maz() -> int { (2 + 3; return 0; }",
            "func maz() -> int { (); return 0; }",
            "func maz() -> int { 2 + ; return 0; }",
            "func maz() -> int { print(abs()); return 0; }",
            "func maz() -> int { print(abs(1, 2)); return 0; }",
            "func maz() -> int { print(Abs(-5)); return 0; }",
            "func maz() -> int { print(min()); return 0; }",
            "func maz() -> int { print(min(1)); return 0; }",
            "func maz() -> int { print(max(1, 2, 3)); return 0; }",
            "func maz() -> int { print(max(1 2)); return 0; }",
            "func maz() -> int { print(Max(1, 2)); return 0; }",
            "func maz() -> int { print(readInt(1)); return 0; }",
            "func maz() -> int { print(\"min\"(1, 2)); return 0; }",
            "func maz() -> int { print(unknown(1)); return 0; }",
            "func maz() -> int { print(1 + print(2)); return 0; }",
            "func maz() -> int { print(); return 0; }",
            "func maz() -> int { print(readint()); return 0; }",
            "func maz() -> int { print(ReadInt()); return 0; }",
        };
    }

    public static TheoryData<string, string> PrintPrograms()
    {
        return new TheoryData<string, string>
        {
            { "func maz() -> int { print(42); return 0; }", "42" },
            { "func maz() -> int { print(+5); return 0; }", "5" },
            { "func maz() -> int { print(-5); return 0; }", "-5" },
            { "func maz() -> int { print(--5); return 0; }", "5" },
            { "func maz() -> int { print(---5); return 0; }", "-5" },
            { "func maz() -> int { print(6 * 7); return 0; }", "42" },
            { "func maz() -> int { print(10 / 3); return 0; }", "3" },
            { "func maz() -> int { print(-7 / 3); return 0; }", "-2" },
            { "func maz() -> int { print(7 / -3); return 0; }", "-2" },
            { "func maz() -> int { print(24 / 3 * 2); return 0; }", "16" },
            { "func maz() -> int { print(2 + 3); return 0; }", "5" },
            { "func maz() -> int { print(10 - 3); return 0; }", "7" },
            { "func maz() -> int { print(20 - 5 - 3); return 0; }", "12" },
            { "func maz() -> int { print(2 + 3 * 4); return 0; }", "14" },
            { "func maz() -> int { print(20 - 8 / 2); return 0; }", "16" },
            { "func maz() -> int { print((2 + 3) * 4); return 0; }", "20" },
            { "func maz() -> int { print(2 * (3 + 4)); return 0; }", "14" },
            { "func maz() -> int { print(-(2 + 3)); return 0; }", "-5" },
            { "func maz() -> int { print(((2 + 3) * 4)); return 0; }", "20" },
            { "func maz() -> int { print(abs(-5)); return 0; }", "5" },
            { "func maz() -> int { print(abs(5)); return 0; }", "5" },
            { "func maz() -> int { print(abs(0)); return 0; }", "0" },
            { "func maz() -> int { print(abs(abs(2 - 5))); return 0; }", "3" },
            { "func maz() -> int { print(min(3, 7)); return 0; }", "3" },
            { "func maz() -> int { print(min(7, 3)); return 0; }", "3" },
            { "func maz() -> int { print(max(3, 7)); return 0; }", "7" },
            { "func maz() -> int { print(max(7, 3)); return 0; }", "7" },
            { "func maz() -> int { print(min(-3, -8)); return 0; }", "-8" },
            { "func maz() -> int { print(max(min(8, 3), abs(-5))); return 0; }", "5" },
        };
    }

    public static TheoryData<string, Type> RuntimeErrorPrograms()
    {
        return new TheoryData<string, Type>
        {
            { "func maz() -> int { print(10 / 0); return 0; }", typeof(DivideByZeroException) },
            { "func maz() -> int { print(2147483647 * 2); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(2147483647 + 1); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(-2147483647 - 2); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(-(-2147483647 - 1)); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print((-2147483647 - 1) / -1); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(abs(-2147483647 - 1)); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(2147483648); return 0; }", typeof(LexerException) },
        };
    }

    public static TheoryData<string, string, string> ReadPrograms()
    {
        return new TheoryData<string, string, string>
        {
            { "func maz() -> int { print(readInt()); return 0; }", "42", "42" },
            { "func maz() -> int { print(readInt()); return 0; }", "-15", "-15" },
            { "func maz() -> int { print(readInt()); return 0; }", "+7", "7" },
            { "func maz() -> int { print(readInt() - readInt()); return 0; }", "10\n3", "7" },
            { "func maz() -> int { print(readInt()); return 0; }", "-2147483648", "-2147483648" },
            { "func maz() -> int { print(max(readInt(), readInt() + 10)); return 0; }", "100\n1", "100" },
            { "func maz() -> int { print(readInt()); return 0; }", "0042", "42" },
            { "func maz() -> int { print(readInt()); return 0; }", " 42 ", "42" },
            { "func maz() -> int { print(readInt()); return 0; }", "\t\v42\f", "42" },
        };
    }

    public static TheoryData<string, Type> InvalidInputs()
    {
        return new TheoryData<string, Type>
        {
            { "abc", typeof(FormatException) },
            { "\n", typeof(FormatException) },
            { "   \t\n", typeof(FormatException) },
            { "+", typeof(FormatException) },
            { "1.5", typeof(FormatException) },
            { "42\0", typeof(FormatException) },
            { "4 2", typeof(FormatException) },
            { "", typeof(EndOfStreamException) },
            { "2147483648", typeof(OverflowException) },
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void ParseProgramAcceptsValidPrograms(string code)
    {
        AshParser parser = new(code, TextReader.Null, TextWriter.Null);

        Exception? exception = Record.Exception(() => parser.ParseProgram());

        Assert.Null(exception);
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void ParseProgramRejectsInvalidPrograms(string code)
    {
        AshParser parser = new(code, TextReader.Null, TextWriter.Null);

        Exception? exception = Record.Exception(() => parser.ParseProgram());

        Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [MemberData(nameof(PrintPrograms))]
    public void ParseProgramPrintsInteger(string code, string expected)
    {
        using StringWriter writer = new(CultureInfo.InvariantCulture);
        AshParser parser = new(code, TextReader.Null, writer);

        int exitCode = parser.ParseProgram();

        Assert.Equal(0, exitCode);
        Assert.Equal(expected + Environment.NewLine, writer.ToString());
    }

    [Theory]
    [MemberData(nameof(RuntimeErrorPrograms))]
    public void ParseProgramRejectsRuntimeErrors(string code, Type expectedType)
    {
        AshParser parser = new(code, TextReader.Null, TextWriter.Null);

        Exception? exception = Record.Exception(() => parser.ParseProgram());

        Assert.IsType(expectedType, exception);
    }

    [Theory]
    [MemberData(nameof(ReadPrograms))]
    public void ParseProgramReadsInteger(string code, string input, string expected)
    {
        using StringReader reader = new(input);
        using StringWriter writer = new(CultureInfo.InvariantCulture);
        AshParser parser = new(code, reader, writer);

        int exitCode = parser.ParseProgram();

        Assert.Equal(0, exitCode);
        Assert.Equal(expected + Environment.NewLine, writer.ToString());
    }

    [Theory]
    [MemberData(nameof(InvalidInputs))]
    public void ParseProgramRejectsInvalidInput(string input, Type expectedType)
    {
        string code = "func maz() -> int { print(readInt()); return 0; }";
        using StringReader reader = new(input);
        AshParser parser = new(code, reader, TextWriter.Null);

        Exception? exception = Record.Exception(() => parser.ParseProgram());

        Assert.IsType(expectedType, exception);
    }

    [Fact]
    public void ParseProgramReturnsExitCode()
    {
        AshParser parser = new("func maz() -> int { return 42; }", TextReader.Null, TextWriter.Null);

        int exitCode = parser.ParseProgram();

        Assert.Equal(42, exitCode);
    }

    [Fact]
    public void ParseProgramRejectsLexicalError()
    {
        AshParser parser = new("func maz() -> int { print(@); return 0; }", TextReader.Null, TextWriter.Null);

        Assert.Throws<LexerException>(() => parser.ParseProgram());
    }

    [Fact]
    public void ParseProgramPrintsIntegerRegardlessOfCulture()
    {
        NumberFormatInfo numberFormat = new()
        {
            NegativeSign = "\u2212",
        };
        using StringWriter writer = new(numberFormat);
        AshParser parser = new("func maz() -> int { print(-42); return 0; }", TextReader.Null, writer);

        parser.ParseProgram();

        Assert.Equal("-42" + Environment.NewLine, writer.ToString());
    }
}