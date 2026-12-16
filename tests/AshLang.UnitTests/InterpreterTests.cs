using System.Globalization;

namespace AshLang.UnitTests;

public class InterpreterTests
{
    public static TheoryData<string, string, string, int> ValidPrograms()
    {
        return new TheoryData<string, string, string, int>
        {
            { "func maz() -> int { print(2 + 3 * 4); return 0; }", "", "14\n", 0 },
            { "func maz() -> int { print((2 + 3) * 4); return 0; }", "", "20\n", 0 },
            { "func maz() -> int { print(20 - 5 - 3); return 0; }", "", "12\n", 0 },
            { "func maz() -> int { print(10 / 3); return 0; }", "", "3\n", 0 },
            { "func maz() -> int { print(--5); return 0; }", "", "5\n", 0 },
            { "func maz() -> int { print(abs(-7)); return 0; }", "", "7\n", 0 },
            { "func maz() -> int { print(min(3, 8)); return 0; }", "", "3\n", 0 },
            { "func maz() -> int { print(max(3, 8)); return 0; }", "", "8\n", 0 },
            { "func maz() -> int { print(readInt() * 2); return 0; }", "21", "42\n", 0 },
            { "func maz() -> int { print(readInt() - readInt()); return 0; }", "10\n3", "7\n", 0 },
            { "func maz() -> int { return 0; }", "", "", 0 },
            { "func maz() -> int { 2 + 3; 42; return 7; }", "", "", 7 },
            { "func maz() -> int { print(1); 42; print(2); print(3); return 0; }", "", "1\n2\n3\n", 0 },
        };
    }

    public static TheoryData<string, string> InvalidPrograms()
    {
        return new TheoryData<string, string>
        {
            { "func main() -> int { return 0; }", "" },
            { "func maz() -> int { print(10 / 0); return 0; }", "" },
            { "func maz() -> int { print(readInt()); return 0; }", "abc" },
            { "func maz() -> int { print(42) return 0; }", "" },
            { "func maz() -> int { print(2147483647 + 1); return 0; }", "" },
            { "func maz() -> int { print(min(1)); return 0; }", "" },
            { "func maz() -> int { @; return 0; }", "" },
            { "func maz() -> int { print(readInt()); return 0; }", "" },
            { "func maz() -> int { print(2147483648); return 0; }", "" },
            { "func maz() -> int { print(readint()); return 0; }", "5" },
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
        string code = "func maz() -> int { print(1); print(10 / 0); print(2); return 0; }";
        using StringWriter output = new(CultureInfo.InvariantCulture);
        using StringWriter error = new(CultureInfo.InvariantCulture);
        try
        {
            File.WriteAllText(path, code);
            int exitCode = Program.Run([path], TextReader.Null, output, error);
            Assert.Equal(1, exitCode);
            Assert.Equal("1" + Environment.NewLine, output.ToString());
            Assert.NotEmpty(error.ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }
}