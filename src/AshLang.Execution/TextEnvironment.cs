using System.Globalization;

namespace AshLang.Execution;

public sealed class TextEnvironment : IEnvironment
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public TextEnvironment(TextReader? input = null, TextWriter? output = null)
    {
        _input = input ?? Console.In;
        _output = output ?? Console.Out;
    }

    public int ReadInt()
    {
        string? line = _input.ReadLine();
        if (line is null)
        {
            throw new EndOfStreamException("Unexpected end of input.");
        }

        if (line.Contains('\0', StringComparison.Ordinal))
        {
            throw new FormatException("Invalid integer input.");
        }

        string trimmed = line.Trim(' ', '\t', '\r', '\n', '\f');
        return int.Parse(trimmed, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
    }

    public void Print(int value)
    {
        _output.WriteLine(value.ToString(CultureInfo.InvariantCulture));
    }
}