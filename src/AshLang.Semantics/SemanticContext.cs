using AshLang.Ast;
using AshLang.Ast.Declarations;

namespace AshLang.Semantics;

internal sealed class SemanticContext
{
    public const string EntryPointName = "maz";

    private static readonly Dictionary<string, BuiltinFunctionKind> BuiltinFunctions = new(StringComparer.Ordinal)
    {
        { "print", BuiltinFunctionKind.Print },
        { "readInt", BuiltinFunctionKind.ReadInt },
        { "readDouble", BuiltinFunctionKind.ReadDouble },
        { "abs", BuiltinFunctionKind.Abs },
        { "min", BuiltinFunctionKind.Min },
        { "max", BuiltinFunctionKind.Max },
        { "toInt", BuiltinFunctionKind.ToInt },
        { "toDouble", BuiltinFunctionKind.ToDouble },
    };

    public Dictionary<string, FunctionDeclaration> Functions { get; } = new(StringComparer.Ordinal);

    public static bool TryResolveBuiltin(string name, out BuiltinFunctionKind builtin)
    {
        return BuiltinFunctions.TryGetValue(name, out builtin);
    }

    public static bool IsValueType(AstType type)
    {
        return type is AstType.Int or AstType.Double or AstType.Bool;
    }

    public static bool IsNumericType(AstType type)
    {
        return type is AstType.Int or AstType.Double;
    }

    public static AstType GetDeclarationType(Declaration declaration)
    {
        return declaration switch
        {
            VariableDeclaration variable => variable.Type,
            ParameterDeclaration parameter => parameter.Type,
            _ => throw new InvalidOperationException($"Unsupported value declaration '{declaration.GetType().Name}'."),
        };
    }

    public static string FormatType(AstType type)
    {
        return type switch
        {
            AstType.Int => "int",
            AstType.Double => "double",
            AstType.Bool => "bool",
            AstType.Void => "void",
            _ => type.ToString(),
        };
    }
}