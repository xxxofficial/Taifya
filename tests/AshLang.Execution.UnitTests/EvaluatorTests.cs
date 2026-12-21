using System.Globalization;

using AshLang.Ast;

using AshParser = AshLang.Parser.Parser;

namespace AshLang.Execution.UnitTests;

public class EvaluatorTests
{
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
            { "func maz() -> int { print(min(5070, 4090, -1080, 9070)); return 0; }", "-1080" },
            { "func maz() -> int { print(max(2147483647, 2147483646)); return 0; }", "2147483647" },
            { "func maz() -> int { print(max(580, 4090, 9070, 6900)); return 0; }", "9070" },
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
            { "func ellie() -> int { return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> void { return; }", typeof(InvalidOperationException) },
            { "func maz(int x) -> int { return x; }", typeof(InvalidOperationException) },
            { "func maz() -> int { }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(67); }", typeof(InvalidOperationException) },
            { "func maz() -> int { return; }", typeof(InvalidOperationException) },
            { "func f() -> void { return 1; } func maz() -> int { f(); return 0; }", typeof(InvalidOperationException) },
            { "func f() -> void { } func maz() -> int { int x = f(); return x; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(67 + print(4090)); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(abs()); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(abs(4090, 5070)); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(min()); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(min(67)); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(max()); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(max(1080)); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(readInt(67)); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(abby(67)); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { int x; print(x); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { int x = 1; int x = 2; return x; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(x); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { x = 5; return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { { int x = 5; } print(x); return 0; }", typeof(InvalidOperationException) },
            { "func f(int x) -> int { int x = 2; return x; } func maz() -> int { return f(1); }", typeof(InvalidOperationException) },
            { "func f(int x, int x) -> int { return x; } func maz() -> int { return f(1, 2); }", typeof(InvalidOperationException) },
            { "func f() -> int { return 1; } func f() -> int { return 2; } func maz() -> int { return f(); }", typeof(InvalidOperationException) },
            { "func f(int a) -> int { return a; } func maz() -> int { return f(); }", typeof(InvalidOperationException) },
            { "func loop() -> int { return loop(); } func maz() -> int { return loop(); }", typeof(InvalidOperationException) },
            { "func readOuter() -> int { return x; } func maz() -> int { int x = 10; return readOuter(); }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(min(readInt())); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(max(readInt())); return 0; }", typeof(InvalidOperationException) },
            { "func maz() -> int { print(print(1) + readInt()); return 0; }", typeof(InvalidOperationException) },
        };
    }

    public static TheoryData<string, string, int> ExecutionPrograms()
    {
        return new TheoryData<string, string, int>
        {
            { "func maz() -> int { return 67; }", "", 67 },
            {
                """
                func maz() -> int {
                    int x = 10;
                    int y;
                    y = x + 5;
                    {
                        int x = 100;
                        print(x);
                        y = y + x;
                    }
                    print(x);
                    print(y);
                    return 0;
                }
                """,
                "100\n10\n115\n",
                0
            },
            {
                """
                func maz() -> int {
                    logSum(10, 20);
                    print(constant());
                    return earlyReturn();
                }

                func logSum(int a, int b) -> void {
                    print(add(a, b));
                    return;
                    print(999);
                }

                func add(int left, int right) -> int {
                    return left + right;
                }

                func constant() -> int {
                    return 42;
                }

                func earlyReturn() -> int {
                    {
                        return 7;
                    }
                    print(888);
                    return 0;
                }
                """,
                "30\n42\n",
                7
            },
            {
                """
                func emit(int value) -> int {
                    print(value);
                    return value;
                }

                func combine(int a, int b, int c) -> int {
                    return a * 100 + b * 10 + c;
                }

                func maz() -> int {
                    print(combine(emit(1), emit(2), emit(3)));
                    return 0;
                }
                """,
                "1\n2\n3\n123\n",
                0
            },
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
    [MemberData(nameof(PrintPrograms))]
    public void EvaluatePrintsExpectedInteger(string code, string expected)
    {
        (int exitCode, string output) = Execute(code);

        Assert.Equal(0, exitCode);
        Assert.Equal(expected + Environment.NewLine, output);
    }

    [Theory]
    [MemberData(nameof(RuntimeErrorPrograms))]
    public void EvaluateRejectsRuntimeErrors(string code, Type expectedType)
    {
        Exception? exception = Record.Exception(() => Execute(code));

        Assert.IsType(expectedType, exception);
    }

    [Theory]
    [MemberData(nameof(ReadPrograms))]
    public void EvaluateReadsInteger(string code, string input, string expected)
    {
        (int exitCode, string output) = Execute(code, input);

        Assert.Equal(0, exitCode);
        Assert.Equal(expected + Environment.NewLine, output);
    }

    [Theory]
    [MemberData(nameof(InvalidInputs))]
    public void EvaluateRejectsInvalidInput(string input, Type expectedType)
    {
        string code = "func maz() -> int { print(readInt()); return 0; }";

        Exception? exception = Record.Exception(() => Execute(code, input));

        Assert.IsType(expectedType, exception);
    }

    [Theory]
    [MemberData(nameof(ExecutionPrograms))]
    public void EvaluateExecutesProgram(string code, string expectedOutput, int expectedExitCode)
    {
        (int exitCode, string output) = Execute(code);

        Assert.Equal(expectedExitCode, exitCode);
        Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output);
    }

    [Fact]
    public void EvaluatePrintsIntegerRegardlessOfCulture()
    {
        NumberFormatInfo numberFormat = new()
        {
            NegativeSign = "\u2212",
        };
        using StringWriter writer = new(numberFormat);
        AshParser parser = new("func maz() -> int { print(-5070); return 0; }");
        ProgramNode program = parser.ParseProgram();
        AstEvaluator evaluator = new(new TextEnvironment(TextReader.Null, writer));

        evaluator.Evaluate(program);

        Assert.Equal("-5070" + Environment.NewLine, writer.ToString());
    }

    private static (int ExitCode, string Output) Execute(string code, string input = "")
    {
        using StringReader reader = new(input);
        using StringWriter writer = new(CultureInfo.InvariantCulture);
        AshParser parser = new(code);
        ProgramNode program = parser.ParseProgram();
        AstEvaluator evaluator = new(new TextEnvironment(reader, writer));

        int exitCode = evaluator.Evaluate(program);
        return (exitCode, writer.ToString());
    }
}