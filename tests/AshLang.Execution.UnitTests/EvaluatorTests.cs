using System.Globalization;

using AshLang.Ast;
using AshLang.Semantics;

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
            { "func maz() -> int { print(17 % 5); return 0; }", "2" },
            { "func maz() -> int { print(-17 % 5); return 0; }", "-2" },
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
            { "func maz() -> int { print(1.5 + 2.25); return 0; }", "3.75" },
            { "func maz() -> int { print(7.5 / 2.5); return 0; }", "3" },
            { "func maz() -> int { print(abs(-0.0)); return 0; }", "0" },
            { "func maz() -> int { print(abs(-3.5)); return 0; }", "3.5" },
            { "func maz() -> int { print(min(3.5, 1.25, 2.75)); return 0; }", "1.25" },
            { "func maz() -> int { print(max(3.5, 1.25, 2.75)); return 0; }", "3.5" },
            { "func maz() -> int { print(toDouble(7) / 2.0); return 0; }", "3.5" },
            { "func maz() -> int { print(toInt(3.9)); return 0; }", "3" },
            { "func maz() -> int { print(toInt(-3.9)); return 0; }", "-3" },
            { "func maz() -> int { print(true); return 0; }", "true" },
            { "func maz() -> int { print(false); return 0; }", "false" },
            { "func maz() -> int { print(!false); return 0; }", "true" },
            { "func maz() -> int { print(true ^ true); return 0; }", "false" },
            { "func maz() -> int { print(true ^ false); return 0; }", "true" },
            { "func maz() -> int { print(3 < 5 && 5 <= 5 && 6 > 4 && 4 >= 4); return 0; }", "true" },
            { "func maz() -> int { print(2.5 < 2.5 || 2.5 != 2.5); return 0; }", "false" },
            { "func maz() -> int { print(false && (1 / 0 == 0)); return 0; }", "false" },
            { "func maz() -> int { print(true || (1 / 0 == 0)); return 0; }", "true" },
        };
    }

    public static TheoryData<string, Type?> RuntimeErrorPrograms()
    {
        return new TheoryData<string, Type?>
        {
            { "func maz() -> int { print(1080 / 0); return 0; }", typeof(DivideByZeroException) },
            { "func maz() -> int { print(10 % 0); return 0; }", typeof(DivideByZeroException) },
            { "func maz() -> int { print(1.5 / 0.0); return 0; }", null },
            { "func maz() -> int { print(2147483647 * 2); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(2147483647 + 1); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(-2147483647 - 580); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(-(-2147483647 - 1)); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print((-2147483647 - 1) / -1); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print((-2147483647 - 1) % -1); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(abs(-2147483647 - 1)); return 0; }", typeof(OverflowException) },
            { "func maz() -> int { print(toInt(3000000000.0)); return 0; }", typeof(OverflowException) },
            { "func loop() -> int { return loop(); } func maz() -> int { return loop(); }", null },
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
            {
                """
                func sideEffect(bool result, int marker) -> bool {
                    print(marker);
                    return result;
                }

                func maz() -> int {
                    bool a = sideEffect(false, 1) && sideEffect(true, 2);
                    bool b = sideEffect(true, 3) || sideEffect(false, 4);
                    print(a);
                    print(b);
                    return 0;
                }
                """,
                "1\n3\nfalse\ntrue\n",
                0
            },
            {
                """
                func classify(int n) -> int {
                    if (n < 0) {
                        return -1;
                    } else if (n == 0) {
                        return 0;
                    } else {
                        return 1;
                    }
                }

                func maz() -> int {
                    print(classify(-5));
                    print(classify(0));
                    print(classify(8));
                    return 0;
                }
                """,
                "-1\n0\n1\n",
                0
            },
            {
                """
                func maz() -> int {
                    int sum = 0;
                    for (int i = 1; i <= 6; i = i + 1) {
                        if (i % 2 == 0) {
                            continue;
                        }
                        if (i == 5) {
                            break;
                        }
                        int term = i * 10;
                        sum = sum + term;
                    }
                    print(sum);
                    return 0;
                }
                """,
                "40\n",
                0
            },
            {
                """
                func maz() -> int {
                    int total = 0;
                    int i = 0;
                    while (i < 4) {
                        i = i + 1;
                        int j = 0;
                        while (j < 4) {
                            j = j + 1;
                            if (j == 2) {
                                break;
                            }
                            total = total + 1;
                        }
                    }
                    print(total);
                    return 0;
                }
                """,
                "4\n",
                0
            },
            {
                """
                func isEven(int n) -> bool {
                    if (n == 0) {
                        return true;
                    } else {
                        return isOdd(n - 1);
                    }
                }

                func isOdd(int n) -> bool {
                    if (n == 0) {
                        return false;
                    } else {
                        return isEven(n - 1);
                    }
                }

                func maz() -> int {
                    print(isEven(6));
                    print(isOdd(6));
                    print(isOdd(7));
                    return 0;
                }
                """,
                "true\nfalse\ntrue\n",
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
            { "func maz() -> int { print(readDouble()); return 0; }", "3.14", "3.14" },
            { "func maz() -> int { print(readDouble()); return 0; }", " -0.5\t", "-0.5" },
            { "func maz() -> int { print(readDouble()); return 0; }", "+42", "42" },
        };
    }

    public static TheoryData<string, string, Type> InvalidInputs()
    {
        return new TheoryData<string, string, Type>
        {
            { "func maz() -> int { print(readInt()); return 0; }", "Jensen Huang", typeof(FormatException) },
            { "func maz() -> int { print(readInt()); return 0; }", "IPhone 67", typeof(FormatException) },
            { "func maz() -> int { print(readInt()); return 0; }", "\n", typeof(FormatException) },
            { "func maz() -> int { print(readInt()); return 0; }", "   \t\n", typeof(FormatException) },
            { "func maz() -> int { print(readInt()); return 0; }", "+", typeof(FormatException) },
            { "func maz() -> int { print(readInt()); return 0; }", "6.7", typeof(FormatException) },
            { "func maz() -> int { print(readInt()); return 0; }", "67\0", typeof(FormatException) },
            { "func maz() -> int { print(readInt()); return 0; }", "40 90", typeof(FormatException) },
            { "func maz() -> int { print(readInt()); return 0; }", "", typeof(EndOfStreamException) },
            { "func maz() -> int { print(readInt()); return 0; }", "2147483648", typeof(OverflowException) },
            { "func maz() -> int { print(readInt()); return 0; }", "\v5070", typeof(FormatException) },
            { "func maz() -> int { print(readDouble()); return 0; }", "NaN", typeof(FormatException) },
            { "func maz() -> int { print(readDouble()); return 0; }", "Infinity", typeof(FormatException) },
            { "func maz() -> int { print(readDouble()); return 0; }", "1e5", typeof(FormatException) },
            { "func maz() -> int { print(readDouble()); return 0; }", ".", typeof(FormatException) },
            { "func maz() -> int { print(readDouble()); return 0; }", "\v1.5", typeof(FormatException) },
            { "func maz() -> int { print(readDouble()); return 0; }", "", typeof(EndOfStreamException) },
        };
    }

    [Theory]
    [MemberData(nameof(PrintPrograms))]
    public void EvaluatePrintsExpectedValue(string code, string expected)
    {
        (int exitCode, string output) = Execute(code);

        Assert.Equal(0, exitCode);
        Assert.Equal(expected + Environment.NewLine, output);
    }

    [Theory]
    [MemberData(nameof(RuntimeErrorPrograms))]
    public void EvaluateRejectsRuntimeErrors(string code, Type? expectedInnerType)
    {
        RuntimeException exception = Assert.Throws<RuntimeException>(() => Execute(code));

        Assert.True(exception.Line >= 1);
        Assert.True(exception.Column >= 1);
        if (expectedInnerType is not null)
        {
            Assert.IsType(expectedInnerType, exception.InnerException);
        }
    }

    [Theory]
    [MemberData(nameof(ReadPrograms))]
    public void EvaluateReadsInputValue(string code, string input, string expected)
    {
        (int exitCode, string output) = Execute(code, input);

        Assert.Equal(0, exitCode);
        Assert.Equal(expected + Environment.NewLine, output);
    }

    [Theory]
    [MemberData(nameof(InvalidInputs))]
    public void EvaluateRejectsInvalidInput(string code, string input, Type expectedInnerType)
    {
        RuntimeException exception = Assert.Throws<RuntimeException>(() => Execute(code, input));

        Assert.IsType(expectedInnerType, exception.InnerException);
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
    public void EvaluatePrintsNumbersRegardlessOfCulture()
    {
        NumberFormatInfo numberFormat = new()
        {
            NegativeSign = "\u2212",
            NumberDecimalSeparator = ",",
        };
        using StringWriter writer = new(numberFormat);
        AshParser parser = new("func maz() -> int { print(-5070); print(-3.5); return 0; }");
        ProgramNode program = parser.ParseProgram();
        SemanticAnalyzer analyzer = new();
        analyzer.Analyze(program);
        AstEvaluator evaluator = new(new TextEnvironment(TextReader.Null, writer));

        evaluator.Evaluate(program);

        Assert.Equal($"-5070{Environment.NewLine}-3.5{Environment.NewLine}", writer.ToString());
    }

    private static (int ExitCode, string Output) Execute(string code, string input = "")
    {
        using StringReader reader = new(input);
        using StringWriter writer = new(CultureInfo.InvariantCulture);
        AshParser parser = new(code);
        ProgramNode program = parser.ParseProgram();
        SemanticAnalyzer analyzer = new();
        analyzer.Analyze(program);
        AstEvaluator evaluator = new(new TextEnvironment(reader, writer));

        int exitCode = evaluator.Evaluate(program);
        return (exitCode, writer.ToString());
    }
}