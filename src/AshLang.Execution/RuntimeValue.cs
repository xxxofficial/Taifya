using AshLang.Ast;

namespace AshLang.Execution;

public readonly struct RuntimeValue
{
    private readonly int _intValue;
    private readonly double _doubleValue;
    private readonly bool _boolValue;

    private RuntimeValue(AstType type, int intValue, double doubleValue, bool boolValue)
    {
        Type = type;
        _intValue = intValue;
        _doubleValue = doubleValue;
        _boolValue = boolValue;
    }

    public static RuntimeValue Void => new(AstType.Void, 0, 0.0, false);

    public AstType Type { get; }

    public static RuntimeValue FromInt(int value)
    {
        return new RuntimeValue(AstType.Int, value, 0.0, false);
    }

    public static RuntimeValue FromDouble(double value)
    {
        return new RuntimeValue(AstType.Double, 0, value, false);
    }

    public static RuntimeValue FromBool(bool value)
    {
        return new RuntimeValue(AstType.Bool, 0, 0.0, value);
    }

    public int AsInt()
    {
        if (Type != AstType.Int)
        {
            throw new InvalidOperationException($"Expected 'int' runtime value, got '{Type}'.");
        }

        return _intValue;
    }

    public double AsDouble()
    {
        if (Type != AstType.Double)
        {
            throw new InvalidOperationException($"Expected 'double' runtime value, got '{Type}'.");
        }

        return _doubleValue;
    }

    public bool AsBool()
    {
        if (Type != AstType.Bool)
        {
            throw new InvalidOperationException($"Expected 'bool' runtime value, got '{Type}'.");
        }

        return _boolValue;
    }
}