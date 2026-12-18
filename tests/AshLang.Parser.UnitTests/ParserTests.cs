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
            "func maz() -> int { return 67; } /* Ellie and Joel */",
            "func maz ( ) -> int { /* IPhone 67 */ return 4090 ; }",
            "/* Returns number */ func maz() -> int { return 0; }",
            "func maz() -> int { 67; return 0; }",
            "func maz() -> int { 4090; 5070; 9070; return 0; }",
            "func maz() -> int { -67; return 0; }",
            "func maz() -> int { +6900; return 0; }",
            "func maz() -> int { --1080; return 0; }",
        };
    }

    public static TheoryData<string> InvalidPrograms()
    {
        return new TheoryData<string>
        {
            "func ellie() -> int { return 0; }",
            "void maz() -> int { return 0; }",
            "func Maz() -> int { return 0; }",
            "func maz() int { return 0; }",
            "func maz() -> void { return 0; }",
            "func maz( -> int { return 0; }",
            "func maz -> int { return 0; }",
            "func maz() -> int { }",
            "func maz() -> int { print(67); }",
            "func maz() -> int { return 4090; ",
            "func maz() -> int  return 0; } ",
            "func maz() -> int ( return 1; } ",
            "func maz() -> int { return 0; ] ",
            "func maz() -> int [ print(-7); return 1; ] ",
            "func maz() -> int ( return 0; ) ",
            "func maz() -> int { return 0; } 5070",
            "",
            "func maz() -> int { return 0; return 1; }",
            "func maz() -> int { return 256; readInt(); }",
            "func maz() -> int { 67 return 0; }",
            "func maz() -> int { return 67 }",
            "func maz() -> int { -; return 0; }",
            "func maz() -> int { +; return 0; }",
            "func maz() -> int { (4090 + 67; return 0; }",
            "func maz() -> int { (); return 0; }",
            "func maz() -> int { 5070 + ; return 0; }",
            "func maz() -> int { 1 - ; return 0; }",
            "func maz() -> int { print(abs()); return 0; }",
            "func maz() -> int { print(abs(4090, 5070)); return 0; }",
            "func maz() -> int { print(Abs(-67)); return 0; }",
            "func maz() -> int { print(min()); return 0; }",
            "func maz() -> int { print(min(67)); return 0; }",
            "func maz() -> int { print(max(580, 4090, 9070)); return 0; }",
            "func maz() -> int { print(max(4090 5070)); return 0; }",
            "func maz() -> int { print(Max(6900, 7900)); return 0; }",
            "func maz() -> int { print(readInt(67)); return 0; }",
            "func maz() -> int { print(\"six seven\"(6, 7)); return 0; }",
            "func maz() -> int { print(abby(67)); return 0; }",
            "func maz() -> int { print(joel(1080)); return 0; }",
            "func maz() -> int { print(67 + print(4090)); return 0; }",
            "func maz() -> int { print(); return 0; }",
            "func maz() -> int { print(readint()); return 0; }",
            "func maz() -> int { print(ReadInt()); return 0; }",
        };
    }

    public static TheoryData<string, string> PrintPrograms()
    {
        return new TheoryData<string, string>
        {
            { "func maz() -> int { print(67); return 0; }", "67" },
            { "func maz() -> int { print(+4090); return 0; }", "4090" },
            { "func maz() -> int { print(-5070); return 0; }", "-5070" },
            { "func maz() -> int { print(--6900); return 0; }", "6900" },
            { "func maz() -> int { print(---1080); return 0; }", "-1080" },
            { "func maz() -> int { print(67 * 10); return 0; }", "670" },
            { "func maz() -> int { print(5070 / 67); return 0; }", "75" },
            { "func maz() -> int { print(-6900 / 67); return 0; }", "-102" },
            { "func maz() -> int { print(7900 / -67); return 0; }", "-117" },
            { "func maz() -> int { print(4090 / 10 * 2); return 0; }", "818" },
            { "func maz() -> int { print(4090 + 980); return 0; }", "5070" },
            { "func maz() -> int { print(9070 - 6900); return 0; }", "2170" },
            { "func maz() -> int { print(7900 - 5070 - 1080); return 0; }", "1750" },
            { "func maz() -> int { print(67 + 1080 * 2); return 0; }", "2227" },
            { "func maz() -> int { print(6900 - 3060 / 2); return 0; }", "5370" },
            { "func maz() -> int { print((580 + 420) * 5); return 0; }", "5000" },
            { "func maz() -> int { print(67 * (40 + 27)); return 0; }", "4489" },
            { "func maz() -> int { print(-(4090 + 67)); return 0; }", "-4157" },
            { "func maz() -> int { print(((9070 - 5070) + 90)); return 0; }", "4090" },
            { "func maz() -> int { print(abs(-6900)); return 0; }", "6900" },
            { "func maz() -> int { print(abs(1080)); return 0; }", "1080" },
            { "func maz() -> int { print(abs(0)); return 0; }", "0" },
            { "func maz() -> int { print(abs(abs(4090 - 5070))); return 0; }", "980" },
            { "func maz() -> int { print(min(4090, 2147483647)); return 0; }", "4090" },
            { "func maz() -> int { print(min(-9070, 6900)); return 0; }", "-9070" },
            { "func maz() -> int { print(min(-1, -2)); return 0; }", "-2" },
            { "func maz() -> int { print(min(-6, 0)); return 0; }", "-6" },
            { "func maz() -> int { print(min(96, 0)); return 0; }", "0" },
            { "func maz() -> int { print(min(-580, -2147483647)); return 0; }", "-2147483647" },
            { "func maz() -> int { print(max(2147483647, 2147483646)); return 0; }", "2147483647" },
            { "func maz() -> int { print(max(1080, -7900)); return 0; }", "1080" },
            { "func maz() -> int { print(max(-2147483647, -2147483646)); return 0; }", "-2147483646" },
            { "func maz() -> int { print(max(min(9070, 5070), abs(-6900))); return 0; }", "6900" },
        };
    }

    public static TheoryData<string, Type> RuntimeErrorPrograms()
    {
        return new TheoryData<string, Type>
        {
            { "func maz() -> int { print(1080 / 0); return 0; }", typeof(DivideByZeroException) },
            { "func maz() -> int { print(2147483647 * 2); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(2147483647 + 1); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(-2147483647 - 580); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(-(-2147483647 - 1)); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print((-2147483647 - 1) / -1); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(abs(-2147483647 - 1)); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(2147483648); return 0; }", typeof(LexerException) },
            { "func maz() -> int { print(-2147483648); return 0; }", typeof(LexerException) },
        };
    }

    public static TheoryData<string, string, string> ReadPrograms()
    {
        return new TheoryData<string, string, string>
        {
            { "func maz() -> int { print(readInt()); return 0; }", "67", "67" },
            { "func maz() -> int { print(readInt()); return 0; }", "-6900", "-6900" },
            { "func maz() -> int { print(readInt()); return 0; }", "+9070", "9070" },
            { "func maz() -> int { print(readInt() - readInt()); return 0; }", "5090\n4090", "1000" },
            { "func maz() -> int { print(readInt()); return 0; }", "-2147483648", "-2147483648" },
            { "func maz() -> int { print(readInt()); +1; return 0; }", "2147483647", "2147483647" },
            { "func maz() -> int { print(max(readInt(), readInt() + 1000)); return 0; }", "6900\n5070", "6900" },
            { "func maz() -> int { print(readInt()); return 0; }", "0067", "67" },
            { "func maz() -> int { print(readInt()); return 0; }", " 1080 ", "1080" },
            { "func maz() -> int { print(readInt()); return 0; }", "\t5070\f", "5070" },
        };
    }

    public static TheoryData<string, Type> InvalidInputs()
    {
        return new TheoryData<string, Type>
        {
            { "Jensen Huang", typeof(FormatException) },
            { "IPhone 67", typeof(FormatException) },
            { "\n", typeof(FormatException) },
            { "   \t\n", typeof(FormatException) },
            { "+", typeof(FormatException) },
            { "6.7", typeof(FormatException) },
            { "67\0", typeof(FormatException) },
            { "40 90", typeof(FormatException) },
            { "", typeof(EndOfStreamException) },
            { "2147483648", typeof(OverflowException) },
            { "\v5070", typeof(FormatException) },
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
        AshParser parser = new("func maz() -> int { return 67; }", TextReader.Null, TextWriter.Null);

        int exitCode = parser.ParseProgram();

        Assert.Equal(67, exitCode);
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
        AshParser parser = new("func maz() -> int { print(-5070); return 0; }", TextReader.Null, writer);

        parser.ParseProgram();

        Assert.Equal("-5070" + Environment.NewLine, writer.ToString());
    }
}