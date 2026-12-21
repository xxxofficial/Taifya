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
        };
    }

    public static TheoryData<string, string> InvalidPrograms()
    {
        return new TheoryData<string, string>
        {
            { "func abby() -> int { return 0; }", "" },
            { "func maz() -> int { print(5090 / 0); return 0; }", "" },
            { "func maz() -> int { print(readInt()); return 0; }", "six seven" },
            { "func maz() -> int { print(67) return 0; }", "" },
            { "func maz() -> int { print(2147483647 + 67); return 0; }", "" },
            { "func maz() -> int { print(2147483648); return 0; }", "" },
            { "func maz() -> int { print(min(1080)); return 0; }", "" },
            { "func maz() -> int { print(max(1080)); return 0; }", "" },
            { "func maz() -> int { @; return 0; }", "" },
            { "func maz() -> int { print(readInt()); return 0; }", "" },
            { "func maz() -> int { print(readint()); return 0; }", "67" },
            { "func maz() -> int { int x; print(x); return 0; }", "" },
            { "func maz() -> int { int x = 1; int x = 2; return x; }", "" },
            { "func maz() -> int { { int x = 1; } print(x); return 0; }", "" },
            { "func f() -> void { } func maz() -> int { int x = f(); return x; }", "" },
            { "func f() -> int { int x = 1; } func maz() -> int { return f(); }", "" },
            { "func f(int a) -> int { return a; } func maz() -> int { return f(1, 2); }", "" },
            { "func readX() -> int { return x; } func maz() -> int { int x = 10; return readX(); }", "" },
            { "func maz() -> int { print(abs(-2147483647 - 1)); return 0; }", "" },
            { "func maz() -> int { return; }", "" },
            { "func f() -> void { return 1; } func maz() -> int { f(); return 0; }", "" },
            { "func emit(int x) -> int { print(x); return x; } func maz() -> int { print(min(emit(1))); return 0; }", "" },
            { "func f(int x) -> int { int x = 2; return x; } func maz() -> int { return f(1); }", "" },
            { "func loop() -> int { return loop(); } func maz() -> int { return loop(); }", "" },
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
    [MemberData(nameof(InvalidPrograms))]
    public void InterpreterRejectsInvalidPrograms(string code, string input)
    {
        (int exitCode, string output, string error) = RunCode(code, input);

        Assert.Equal(1, exitCode);
        Assert.Empty(output);
        Assert.NotEmpty(error);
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
        Assert.NotEmpty(error);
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