using AshLang.Ast;

namespace AshLang.Semantics;

public class SemanticException : Exception
{
    public SemanticException()
    {
    }

    public SemanticException(string message)
        : base(message)
    {
    }

    public SemanticException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public SemanticException(string message, SourcePosition position)
        : base($"{message} at {position.Line}:{position.Column}")
    {
        Line = position.Line;
        Column = position.Column;
    }

    public int Line { get; }

    public int Column { get; }
}