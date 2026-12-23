using System.Globalization;

namespace AshLang.UnitTests;

public class InterpreterTests
{
    public static TheoryData<string, string, string, int> ValidPrograms()
    {
        return new TheoryData<string, string, string, int>
        {
            { "func maz() -> int { print(67 + 1080 * 2); return 0; }", "", "2227\n", 0 },
            { "func maz() -> int { print((580 + 420) * 5); return 0; }", "", "5000\n", 0 },
            { "func maz() -> int { print(9070 - 5070 - 1000); return 0; }", "", "3000\n", 0 },
            { "func maz() -> int { print(6900 / 100); return 0; }", "", "69\n", 0 },
            { "func maz() -> int { print(17 % 5); return 0; }", "", "2\n", 0 },
            { "func maz() -> int { print(--7900); return 0; }", "", "7900\n", 0 },
            { "func maz() -> int { print(abs(-5090)); return 0; }", "", "5090\n", 0 },
            { "func maz() -> int { print(min(1060, 3060)); return 0; }", "", "1060\n", 0 },
            { "func maz() -> int { print(max(6800, 9070)); return 0; }", "", "9070\n", 0 },
            { "func maz() -> int { print(min(4090, 580, 9070, -67)); return 0; }", "", "-67\n", 0 },
            { "func maz() -> int { print(max(1080, 5090, 6900)); return 0; }", "", "6900\n", 0 },
            { "func maz() -> int { print(readInt() * 2); return 0; }", "2045", "4090\n", 0 },
            { "func maz() -> int { print(readInt() - readInt()); return 0; }", "5070\n4090", "980\n", 0 },
            { "func maz() -> int { /* Ellie and Joel */ return 0; }", "", "", 0 },
            { "func maz() -> int { /* Jensen Huang */ 4090 + 5070; 67; return 67; }", "", "", 67 },
            { "func maz() -> int { print(580); 1080; print(6900); print(907); return 0; }", "", "580\n6900\n907\n", 0 },
            {
                "func maz() -> int { print(abs(readInt() * readInt() - readInt() * readInt()) / 2); return 0; }",
                "3\n2\n4\n6",
                "9\n",
                0
            },
            {
                """
                func maz() -> int {
                    int a = 10;
                    int b;
                    b = a * 3 + 5;
                    {
                        int a = 100;
                        print(a);
                        b = b + a;
                    }
                    print(a);
                    print(b);
                    return 0;
                }
                """,
                "",
                "100\n10\n135\n",
                0
            },
            {
                """
                func emit(int x) -> int {
                    print(x);
                    return x;
                }

                func logSum(int a, int b) -> void {
                    print(a + b);
                    return;
                    print(999);
                }

                func maz() -> int {
                    logSum(emit(10), emit(25));
                    return 0;
                }
                """,
                "",
                "10\n25\n35\n",
                0
            },
            {
                """
                func abs(int x) -> int {
                    return x + 100;
                }

                func maz() -> int {
                    print(abs(5));
                    return 0;
                }
                """,
                "",
                "105\n",
                0
            },
            {
                """
                func calc(int x) -> int {
                    return x * 2;
                }

                func maz() -> int {
                    int calc = 21;
                    print(calc(calc));
                    return 0;
                }
                """,
                "",
                "42\n",
                0
            },
            {
                """
                func getAnswer() -> int {
                    return 42;
                }

                func greet() -> void {
                    print(1);
                }

                func maz() -> int {
                    greet();
                    print(getAnswer());
                    return 0;
                }
                """,
                "",
                "1\n42\n",
                0
            },
            { "func maz() -> int { print(1); return 0; print(2); }", "", "1\n", 0 },
            {
                """
                func maz() -> int {
                    print(earlyReturn());
                    return add(20, 22);
                }

                func earlyReturn() -> int {
                    {
                        return 7;
                    }
                    print(999);
                    return 0;
                }

                func add(int a, int b) -> int {
                    return a + b;
                }
                """,
                "",
                "7\n",
                42
            },
            {
                """
                func shadowParam(int x) -> int {
                    {
                        int x = 100;
                        print(x);
                    }
                    return x;
                }

                func maz() -> int {
                    print(shadowParam(5));
                    return 0;
                }
                """,
                "",
                "100\n5\n",
                0
            },
            {
                """
                func maz() -> int {
                    double x = readDouble();
                    int n = readInt();
                    double result = x + toDouble(n) / 2.0;
                    print(result);
                    print(toInt(result));
                    print(min(result, 10.0, abs(-2.5)));
                    print(max(result, 10.0, abs(-2.5)));
                    return 0;
                }
                """,
                "1.25\n5",
                "3.75\n3\n2.5\n10\n",
                0
            },
            {
                """
                func check(bool flag, int tag) -> bool {
                    print(tag);
                    return flag;
                }

                func maz() -> int {
                    print(check(false, 1) && check(true, 2));
                    print(check(true, 3) || check(false, 4));
                    print(true ^ false);
                    print(!true);
                    return 0;
                }
                """,
                "",
                "1\nfalse\n3\ntrue\ntrue\nfalse\n",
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
                    print(isEven(8));
                    print(isOdd(8));
                    print(isEven(7));
                    print(isOdd(7));
                    return 0;
                }
                """,
                "",
                "true\nfalse\nfalse\ntrue\n",
                0
            },
            {
                """
                func maz() -> int {
                    int sum = 0;
                    for (int i = 1; i <= 10; i = i + 1) {
                        if (i % 2 == 0) {
                            continue;
                        }
                        if (i > 7) {
                            break;
                        }
                        sum = sum + i;
                    }
                    print(sum);
                    return 0;
                }
                """,
                "",
                "16\n",
                0
            },
        };
    }

    public static TheoryData<string> SemanticErrorPrograms()
    {
        return new TheoryData<string>
        {
            "func abby() -> int { return 0; }",
            "func maz() -> void { return; }",
            "func maz(int x) -> int { return x; }",
            "func f() -> int { return 1; } func f() -> int { return 2; } func maz() -> int { return f(); }",
            "func f(int x, int x) -> int { return x; } func maz() -> int { return 0; }",
            "func maz() -> int { print(min(1080)); return 0; }",
            "func maz() -> int { print(max(1080)); return 0; }",
            "func maz() -> int { print(readint()); return 0; }",
            "func maz() -> int { int x; print(x); return 0; }",
            "func maz() -> int { int x; if (true) { x = 1; } print(x); return 0; }",
            "func maz() -> int { int x = 1; int x = 2; return x; }",
            "func maz() -> int { { int x = 1; } print(x); return 0; }",
            "func maz() -> int { for (int i = 0; i < 3; i = i + 1) { print(i); } print(i); return 0; }",
            "func f() -> void { } func maz() -> int { int x = f(); return x; }",
            "func f() -> int { int x = 1; } func maz() -> int { return f(); }",
            "func f(bool c) -> int { if (c) { return 1; } } func maz() -> int { return 0; }",
            "func f(int a) -> int { return a; } func maz() -> int { return f(1, 2); }",
            "func f(int a) -> int { return a; } func maz() -> int { return f(1.5); }",
            "func readX() -> int { return x; } func maz() -> int { int x = 10; return readX(); }",
            "func maz() -> int { return; }",
            "func f() -> void { return 1; } func maz() -> int { f(); return 0; }",
            "func emit(int x) -> int { print(x); return x; } func maz() -> int { print(min(emit(1))); return 0; }",
            "func f(int x) -> int { int x = 2; return x; } func maz() -> int { return f(1); }",
            "func maz() -> int { print(1 + 2.5); return 0; }",
            "func maz() -> int { double d = 5; return 0; }",
            "func maz() -> int { int x = 5.5; return 0; }",
            "func maz() -> int { print(5.5 % 2.0); return 0; }",
            "func maz() -> int { int x = true; return 0; }",
            "func maz() -> int { bool b = 1; return 0; }",
            "func maz() -> int { if (1) { print(1); } return 0; }",
            "func maz() -> int { while (1.0) { break; } return 0; }",
            "func maz() -> int { print(!1); return 0; }",
            "func maz() -> int { print(1 && 2); return 0; }",
            "func maz() -> int { print(true < false); return 0; }",
            "func maz() -> int { break; return 0; }",
            "func maz() -> int { continue; return 0; }",
            "func maz() -> int { print(toInt(42)); return 0; }",
            "func maz() -> int { print(toDouble(3.14)); return 0; }",
            "func unused() -> int { return true; } func maz() -> int { return 0; }",
        };
    }

    public static TheoryData<string, string, string> NonSemanticErrorPrograms()
    {
        return new TheoryData<string, string, string>
        {
            { "func maz() -> int { print(5090 / 0); return 0; }", "", "Runtime error:" },
            { "func maz() -> int { print(10 % 0); return 0; }", "", "Runtime error:" },
            { "func maz() -> int { print(1.5 / 0.0); return 0; }", "", "Runtime error:" },
            { "func maz() -> int { print(readInt()); return 0; }", "six seven", "Runtime error:" },
            { "func maz() -> int { print(readInt()); return 0; }", "", "Runtime error:" },
            { "func maz() -> int { print(readDouble()); return 0; }", "NaN", "Runtime error:" },
            { "func maz() -> int { print(2147483647 + 67); return 0; }", "", "Runtime error:" },
            { "func maz() -> int { print(abs(-2147483647 - 1)); return 0; }", "", "Runtime error:" },
            { "func loop() -> int { return loop(); } func maz() -> int { return loop(); }", "", "Runtime error:" },
            { "func maz() -> int { print(67) return 0; }", "", "Syntax error:" },
            { "func maz() -> int { print(2147483648); return 0; }", "", "Lexical error:" },
            { "func maz() -> int { @; return 0; }", "", "Lexical error:" },
        };
    }

    public static TheoryData<string, string> CircleSquareCases()
    {
        return new TheoryData<string, string>
        {
            { "10", "314\n" },
            { "5", "78\n" },
            { "0", "0\n" },
        };
    }

    public static TheoryData<string, string> RectSquareCases()
    {
        return new TheoryData<string, string>
        {
            { "1\n2\n6\n5", "15\n16\n" },
            { "-3\n4\n2\n-1", "25\n20\n" },
            { "0\n0\n0\n7", "0\n14\n" },
        };
    }

    public static TheoryData<string, string> FactorialCases()
    {
        return new TheoryData<string, string>
        {
            { "0", "1\n" },
            { "1", "1\n" },
            { "5", "120\n" },
            { "7", "5040\n" },
        };
    }

    public static TheoryData<string, string> IsPrimeCases()
    {
        return new TheoryData<string, string>
        {
            { "1", "false\n" },
            { "2", "true\n" },
            { "17", "true\n" },
            { "18", "false\n" },
            { "97", "true\n" },
            { "100", "false\n" },
        };
    }

    public static TheoryData<string, string> IsLeapYearCases()
    {
        return new TheoryData<string, string>
        {
            { "2024", "true\n" },
            { "2025", "false\n" },
            { "1900", "false\n" },
            { "2000", "true\n" },
        };
    }

    public static TheoryData<string, string> GcdCases()
    {
        return new TheoryData<string, string>
        {
            { "48\n18", "6\n" },
            { "1071\n462", "21\n" },
            { "-36\n60", "12\n" },
            { "0\n7", "7\n" },
        };
    }

    public static TheoryData<string, string> SqrtCases()
    {
        return new TheoryData<string, string>
        {
            { "0.0", "0\n" },
            { "2.0", "1414\n" },
            { "2.25", "1500\n" },
            { "9.0", "3000\n" },
            { "16.0", "4000\n" },
        };
    }

    public static TheoryData<string[]> InvalidCliArguments()
    {
        return new TheoryData<string[]>
        {
            { [] },
            { [Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))] },
            { [""] },
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void InterpreterExecutesProgram(string code, string input, string expectedOutput, int expectedExitCode)
    {
        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(expectedExitCode, exitCode);
        Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output);
        Assert.Empty(error);
    }

    [Theory]
    [MemberData(nameof(SemanticErrorPrograms))]
    public void InterpreterReportsSemanticErrors(string code)
    {
        (int exitCode, string output, string error) = RunCode(code, "");

        Assert.Equal(1, exitCode);
        Assert.Empty(output);
        Assert.Contains("Semantic error:", error, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(NonSemanticErrorPrograms))]
    public void InterpreterReportsLexicalSyntaxAndRuntimeErrors(string code, string input, string expectedPrefix)
    {
        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(1, exitCode);
        Assert.Empty(output);
        Assert.Contains(expectedPrefix, error, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(CircleSquareCases))]
    public void InterpreterExecutesCircleSquareProgram(string input, string expectedOutput)
    {
        string code = """
            func circleSquare(int radius) -> int {
                int piScaled = 314;
                int radiusSquared = radius * radius;
                return piScaled * radiusSquared / 100;
            }

            func printArea(int area) -> void {
                print(area);
            }

            func maz() -> int {
                int radius = readInt();
                int area = circleSquare(radius);
                printArea(area);
                return 0;
            }
            """;

        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(0, exitCode);
        Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output);
        Assert.Empty(error);
    }

    [Theory]
    [MemberData(nameof(RectSquareCases))]
    public void InterpreterExecutesRectSquareProgram(string input, string expectedOutput)
    {
        string code = """
            func sideLength(int first, int second) -> int {
                return abs(second - first);
            }

            func rectSquare(int width, int height) -> int {
                return width * height;
            }

            func rectPerimeter(int width, int height) -> int {
                return 2 * (width + height);
            }

            func printSummary(int square, int perimeter) -> void {
                print(square);
                print(perimeter);
            }

            func maz() -> int {
                int x1 = readInt();
                int y1 = readInt();
                int x2 = readInt();
                int y2 = readInt();
                int width = sideLength(x1, x2);
                int height = sideLength(y1, y2);
                int square = rectSquare(width, height);
                int perimeter = rectPerimeter(width, height);
                printSummary(square, perimeter);
                return 0;
            }
            """;

        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(0, exitCode);
        Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output);
        Assert.Empty(error);
    }

    [Theory]
    [MemberData(nameof(FactorialCases))]
    public void InterpreterExecutesFactorialProgram(string input, string expectedOutput)
    {
        string code = """
            func factorial(int n) -> int {
                if (n <= 1) {
                    return 1;
                } else {
                    return n * factorial(n - 1);
                }
            }

            func maz() -> int {
                int n = readInt();
                print(factorial(n));
                return 0;
            }
            """;

        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(0, exitCode);
        Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output);
        Assert.Empty(error);
    }

    [Theory]
    [MemberData(nameof(IsPrimeCases))]
    public void InterpreterExecutesIsPrimeProgram(string input, string expectedOutput)
    {
        string code = """
            func isPrime(int n) -> bool {
                if (n < 2) {
                    return false;
                }

                bool prime = true;
                for (int d = 2; d * d <= n; d = d + 1) {
                    if (n % d == 0) {
                        prime = false;
                        break;
                    }
                }

                return prime;
            }

            func maz() -> int {
                int n = readInt();
                print(isPrime(n));
                return 0;
            }
            """;

        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(0, exitCode);
        Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output);
        Assert.Empty(error);
    }

    [Theory]
    [MemberData(nameof(IsLeapYearCases))]
    public void InterpreterExecutesIsLeapYearProgram(string input, string expectedOutput)
    {
        string code = """
            func isLeapYear(int year) -> bool {
                return (year % 4 == 0 && !(year % 100 == 0)) || year % 400 == 0;
            }

            func maz() -> int {
                int year = readInt();
                print(isLeapYear(year));
                return 0;
            }
            """;

        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(0, exitCode);
        Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output);
        Assert.Empty(error);
    }

    [Theory]
    [MemberData(nameof(GcdCases))]
    public void InterpreterExecutesGcdProgram(string input, string expectedOutput)
    {
        string code = """
            func gcd(int a, int b) -> int {
                int x = abs(a);
                int y = abs(b);
                while (y != 0) {
                    int remainder = x % y;
                    x = y;
                    y = remainder;
                }
                return x;
            }

            func maz() -> int {
                int a = readInt();
                int b = readInt();
                print(gcd(a, b));
                return 0;
            }
            """;

        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(0, exitCode);
        Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output);
        Assert.Empty(error);
    }

    [Theory]
    [MemberData(nameof(SqrtCases))]
    public void InterpreterExecutesSqrtProgram(string input, string expectedOutput)
    {
        string code = """
            func newtonSqrt(double x) -> double {
                if (x == 0.0) {
                    return 0.0;
                }

                double guess = x;
                double eps = 0.000000001;
                while (abs(guess * guess - x) > eps) {
                    guess = (guess + x / guess) / toDouble(2);
                }
                return guess;
            }

            func maz() -> int {
                double value = readDouble();
                double root = newtonSqrt(value);
                print(toInt(root * 1000.0 + 0.5));
                return 0;
            }
            """;

        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(0, exitCode);
        Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output);
        Assert.Empty(error);
    }

    [Theory]
    [MemberData(nameof(InvalidCliArguments))]
    public void InterpreterRejectsInvalidArguments(string[] args)
    {
        using StringWriter output = new(CultureInfo.InvariantCulture);
        using StringWriter error = new(CultureInfo.InvariantCulture);
        int exitCode = Program.Run(args, TextReader.Null, output, error);
        Assert.Equal(1, exitCode);
        Assert.Empty(output.ToString());
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void InterpreterStopsExecutionOnError()
    {
        string code = "func maz() -> int { print(67); print(4090 / 0); print(5070); return 0; }";

        (int exitCode, string output, string error) = RunCode(code, "");

        Assert.Equal(1, exitCode);
        Assert.Equal("67" + Environment.NewLine, output);
        Assert.Contains("Runtime error:", error, StringComparison.Ordinal);
    }

    private static (int ExitCode, string Output, string Error) RunCode(string code, string input)
    {
        string path = Path.GetTempFileName();
        using StringReader reader = new(input);
        using StringWriter output = new(CultureInfo.InvariantCulture);
        using StringWriter error = new(CultureInfo.InvariantCulture);
        try
        {
            File.WriteAllText(path, code);
            int exitCode = Program.Run([path], reader, output, error);
            return (exitCode, output.ToString(), error.ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }
}