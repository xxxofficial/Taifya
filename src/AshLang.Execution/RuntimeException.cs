using AshLang.Ast;

namespace AshLang.Execution;

public class RuntimeException : Exception
{
    public RuntimeException()
    {
    }

    public RuntimeException(string message)
        : base(message)
    {
    }

    public RuntimeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public RuntimeException(string message, SourcePosition position)
        : base($"{message} at {position.Line}:{position.Column}")
    {
        Line = position.Line;
        Column = position.Column;
    }

    public RuntimeException(string message, SourcePosition position, Exception innerException)
        : base($"{message} at {position.Line}:{position.Column}", innerException)
    {
        Line = position.Line;
        Column = position.Column;
    }

    public int Line { get; }

    public int Column { get; }
}