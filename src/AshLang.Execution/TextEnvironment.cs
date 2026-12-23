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
        string trimmed = ReadTrimmedLine("Invalid integer input.");
        return int.Parse(trimmed, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
    }

    public double ReadDouble()
    {
        string trimmed = ReadTrimmedLine("Invalid floating-point input.");
        if (!IsValidDecimalRepresentation(trimmed))
        {
            throw new FormatException("Invalid floating-point input.");
        }

        double value = double.Parse(
            trimmed,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture);
        if (!double.IsFinite(value))
        {
            throw new OverflowException("Floating-point input overflow.");
        }

        return value;
    }

    public void Print(int value)
    {
        _output.WriteLine(value.ToString(CultureInfo.InvariantCulture));
    }

    public void Print(double value)
    {
        double normalized = value == 0.0 ? 0.0 : value;
        _output.WriteLine(normalized.ToString(CultureInfo.InvariantCulture));
    }

    public void Print(bool value)
    {
        _output.WriteLine(value ? "true" : "false");
    }

    private static bool IsValidDecimalRepresentation(string text)
    {
        if (text.Length == 0)
        {
            return false;
        }

        int index = text[0] is '+' or '-' ? 1 : 0;
        bool hasDigits = false;
        bool hasDot = false;

        for (int i = index; i < text.Length; i++)
        {
            char c = text[i];
            if (char.IsAsciiDigit(c))
            {
                hasDigits = true;
            }
            else if (c == '.' && !hasDot)
            {
                hasDot = true;
            }
            else
            {
                return false;
            }
        }

        return hasDigits;
    }

    private string ReadTrimmedLine(string invalidMessage)
    {
        string? line = _input.ReadLine();
        if (line is null)
        {
            throw new EndOfStreamException("Unexpected end of input.");
        }

        if (line.Contains('\0', StringComparison.Ordinal))
        {
            throw new FormatException(invalidMessage);
        }

        return line.Trim(' ', '\t', '\r', '\n', '\f');
    }
}