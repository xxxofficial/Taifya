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
            { "func maz() -> int { @; return 0; }", "" },
            { "func maz() -> int { print(readInt()); return 0; }", "" },
            { "func maz() -> int { print(readint()); return 0; }", "67" },
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void InterpreterExecutesProgram(string code, string input, string expectedOutput, int expectedExitCode)
    {
        string path = Path.GetTempFileName();
        using StringReader reader = new(input);
        using StringWriter output = new(CultureInfo.InvariantCulture);
        using StringWriter error = new(CultureInfo.InvariantCulture);
        try
        {
            File.WriteAllText(path, code);
            int exitCode = Program.Run([path], reader, output, error);
            Assert.Equal(expectedExitCode, exitCode);
            Assert.Equal(expectedOutput.Replace("\n", Environment.NewLine, StringComparison.Ordinal), output.ToString());
            Assert.Empty(error.ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void InterpreterRejectsInvalidPrograms(string code, string input)
    {
        string path = Path.GetTempFileName();
        using StringReader reader = new(input);
        using StringWriter output = new(CultureInfo.InvariantCulture);
        using StringWriter error = new(CultureInfo.InvariantCulture);
        try
        {
            File.WriteAllText(path, code);
            int exitCode = Program.Run([path], reader, output, error);
            Assert.Equal(1, exitCode);
            Assert.Empty(output.ToString());
            Assert.NotEmpty(error.ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void InterpreterRejectsMissingArguments()
    {
        using StringWriter output = new(CultureInfo.InvariantCulture);
        using StringWriter error = new(CultureInfo.InvariantCulture);
        int exitCode = Program.Run([], TextReader.Null, output, error);
        Assert.Equal(1, exitCode);
        Assert.Empty(output.ToString());
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void InterpreterRejectsMissingFile()
    {
        using StringWriter output = new(CultureInfo.InvariantCulture);
        using StringWriter error = new(CultureInfo.InvariantCulture);
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        int exitCode = Program.Run([path], TextReader.Null, output, error);
        Assert.Equal(1, exitCode);
        Assert.Empty(output.ToString());
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void InterpreterRejectsEmptyFilePath()
    {
        using StringWriter output = new(CultureInfo.InvariantCulture);
        using StringWriter error = new(CultureInfo.InvariantCulture);
        int exitCode = Program.Run([""], TextReader.Null, output, error);
        Assert.Equal(1, exitCode);
        Assert.Empty(output.ToString());
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void InterpreterStopsExecutionOnError()
    {
        string path = Path.GetTempFileName();
        string code = "func maz() -> int { print(67); print(4090 / 0); print(5070); return 0; }";
        using StringWriter output = new(CultureInfo.InvariantCulture);
        using StringWriter error = new(CultureInfo.InvariantCulture);
        try
        {
            File.WriteAllText(path, code);
            int exitCode = Program.Run([path], TextReader.Null, output, error);
            Assert.Equal(1, exitCode);
            Assert.Equal("67" + Environment.NewLine, output.ToString());
            Assert.NotEmpty(error.ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }
}