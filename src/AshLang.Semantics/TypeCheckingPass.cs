using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;

namespace AshLang.Semantics;

internal sealed class TypeCheckingPass : AbstractPass
{
    public override void Visit(VariableDeclaration node)
    {
        base.Visit(node);

        if (!SemanticContext.IsValueType(node.Type))
        {
            throw new SemanticException(
                $"Type '{SemanticContext.FormatType(node.Type)}' cannot be used for variable '{node.Name}'",
                node.Position);
        }

        if (node.Initializer is not null)
        {
            AstType initializerType = GetResultType(node.Initializer);
            if (initializerType != node.Type)
            {
                throw new SemanticException(
                    $"Cannot initialize variable '{node.Name}' of type '{SemanticContext.FormatType(node.Type)}' with value of type '{SemanticContext.FormatType(initializerType)}'",
                    node.Position);
            }
        }
    }

    public override void Visit(AssignmentStatement node)
    {
        base.Visit(node);

        Declaration declaration = node.ResolvedDeclaration
            ?? throw new InvalidOperationException($"Assignment target '{node.Name}' was not resolved.");
        AstType targetType = SemanticContext.GetDeclarationType(declaration);
        AstType valueType = GetResultType(node.Value);

        if (valueType != targetType)
        {
            throw new SemanticException(
                $"Cannot assign value of type '{SemanticContext.FormatType(valueType)}' to variable '{node.Name}' of type '{SemanticContext.FormatType(targetType)}'",
                node.Position);
        }
    }

    public override void Visit(ReturnStatement node)
    {
        base.Visit(node);

        FunctionDeclaration function = CurrentFunction
            ?? throw new InvalidOperationException("Return statement outside of a function.");
        node.EnclosingFunction = function;

        if (function.ReturnType == AstType.Void)
        {
            if (node.Expression is not null)
            {
                throw new SemanticException("Void function cannot return a value", node.Position);
            }

            return;
        }

        if (node.Expression is null)
        {
            throw new SemanticException(
                $"Function '{function.Name}' must return a value of type '{SemanticContext.FormatType(function.ReturnType)}'",
                node.Position);
        }

        AstType returnType = GetResultType(node.Expression);
        if (returnType != function.ReturnType)
        {
            throw new SemanticException(
                $"Cannot return value of type '{SemanticContext.FormatType(returnType)}' from function '{function.Name}' returning '{SemanticContext.FormatType(function.ReturnType)}'",
                node.Position);
        }
    }

    public override void Visit(IfStatement node)
    {
        base.Visit(node);
        EnsureBooleanCondition(node.Condition, "if");
    }

    public override void Visit(WhileStatement node)
    {
        base.Visit(node);
        EnsureBooleanCondition(node.Condition, "while");
    }

    public override void Visit(ForStatement node)
    {
        base.Visit(node);
        if (node.Condition is not null)
        {
            EnsureBooleanCondition(node.Condition, "for");
        }
    }

    public override void Visit(IntegerLiteralExpression node)
    {
        node.ResultType = AstType.Int;
    }

    public override void Visit(DoubleLiteralExpression node)
    {
        node.ResultType = AstType.Double;
    }

    public override void Visit(BooleanLiteralExpression node)
    {
        node.ResultType = AstType.Bool;
    }

    public override void Visit(VariableExpression node)
    {
        Declaration declaration = node.ResolvedDeclaration
            ?? throw new InvalidOperationException($"Variable '{node.Name}' was not resolved.");
        node.ResultType = SemanticContext.GetDeclarationType(declaration);
    }

    public override void Visit(UnaryExpression node)
    {
        base.Visit(node);
        AstType operandType = GetResultType(node.Operand);

        node.ResultType = node.Operator switch
        {
            UnaryOperator.Plus or UnaryOperator.Minus => CheckNumericUnary(node, operandType),
            UnaryOperator.Not => CheckLogicalNot(node, operandType),
            _ => throw new SemanticException($"Unsupported unary operator '{node.Operator}'", node.Position),
        };
    }

    public override void Visit(BinaryExpression node)
    {
        base.Visit(node);

        AstType leftType = GetResultType(node.Left);
        AstType rightType = GetResultType(node.Right);

        node.ResultType = node.Operator switch
        {
            BinaryOperator.Add or BinaryOperator.Subtract or BinaryOperator.Multiply or BinaryOperator.Divide =>
                CheckArithmeticBinary(node, leftType, rightType),
            BinaryOperator.Modulo =>
                CheckModuloBinary(node, leftType, rightType),
            BinaryOperator.Less or BinaryOperator.LessOrEqual or BinaryOperator.Greater or BinaryOperator.GreaterOrEqual =>
                CheckComparisonBinary(node, leftType, rightType),
            BinaryOperator.Equal or BinaryOperator.NotEqual =>
                CheckEqualityBinary(node, leftType, rightType),
            BinaryOperator.And or BinaryOperator.Or or BinaryOperator.Xor =>
                CheckLogicalBinary(node, leftType, rightType),
            _ => throw new SemanticException($"Unsupported binary operator '{node.Operator}'", node.Position),
        };
    }

    public override void Visit(CallExpression node)
    {
        base.Visit(node);

        if (node.ResolvedFunction is not null)
        {
            CheckUserFunctionCall(node, node.ResolvedFunction);
            return;
        }

        if (node.ResolvedBuiltin is BuiltinFunctionKind builtin)
        {
            CheckBuiltinCall(node, builtin);
            return;
        }

        throw new InvalidOperationException($"Call target '{node.Name}' was not resolved.");
    }

    private static AstType GetResultType(Expression expression)
    {
        return expression.ResultType
            ?? throw new InvalidOperationException($"Expression of type '{expression.GetType().Name}' has no computed ResultType.");
    }

    private static void EnsureBooleanCondition(Expression condition, string constructName)
    {
        AstType conditionType = GetResultType(condition);
        if (conditionType != AstType.Bool)
        {
            throw new SemanticException(
                $"Condition of '{constructName}' must have type 'bool', got '{SemanticContext.FormatType(conditionType)}'",
                condition.Position);
        }
    }

    private static AstType CheckNumericUnary(UnaryExpression node, AstType operandType)
    {
        if (!SemanticContext.IsNumericType(operandType))
        {
            throw new SemanticException(
                $"Unary operator '{node.Operator}' requires a numeric operand, got '{SemanticContext.FormatType(operandType)}'",
                node.Position);
        }

        return operandType;
    }

    private static AstType CheckLogicalNot(UnaryExpression node, AstType operandType)
    {
        if (operandType != AstType.Bool)
        {
            throw new SemanticException(
                $"Logical operator '!' requires a 'bool' operand, got '{SemanticContext.FormatType(operandType)}'",
                node.Position);
        }

        return AstType.Bool;
    }

    private static AstType CheckArithmeticBinary(BinaryExpression node, AstType leftType, AstType rightType)
    {
        if (!SemanticContext.IsNumericType(leftType) || leftType != rightType)
        {
            throw new SemanticException(
                $"Arithmetic operator '{node.Operator}' requires matching numeric operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                node.Position);
        }

        return leftType;
    }

    private static AstType CheckModuloBinary(BinaryExpression node, AstType leftType, AstType rightType)
    {
        if (leftType != AstType.Int || rightType != AstType.Int)
        {
            throw new SemanticException(
                $"Operator '%' is only allowed for 'int' operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                node.Position);
        }

        return AstType.Int;
    }

    private static AstType CheckComparisonBinary(BinaryExpression node, AstType leftType, AstType rightType)
    {
        if (!SemanticContext.IsNumericType(leftType) || leftType != rightType)
        {
            throw new SemanticException(
                $"Comparison operator '{node.Operator}' requires matching numeric operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                node.Position);
        }

        return AstType.Bool;
    }

    private static AstType CheckEqualityBinary(BinaryExpression node, AstType leftType, AstType rightType)
    {
        if (!SemanticContext.IsValueType(leftType) || leftType != rightType)
        {
            throw new SemanticException(
                $"Equality operator '{node.Operator}' requires matching value operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                node.Position);
        }

        return AstType.Bool;
    }

    private static AstType CheckLogicalBinary(BinaryExpression node, AstType leftType, AstType rightType)
    {
        if (leftType != AstType.Bool || rightType != AstType.Bool)
        {
            throw new SemanticException(
                $"Logical operator '{node.Operator}' requires 'bool' operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                node.Position);
        }

        return AstType.Bool;
    }

    private static void ValidateExactArity(CallExpression node, int expected)
    {
        if (node.Arguments.Count != expected)
        {
            throw new SemanticException(
                $"Function '{node.Name}' expects {expected} argument(s), got {node.Arguments.Count}",
                node.Position);
        }
    }

    private static void CheckUserFunctionCall(CallExpression node, FunctionDeclaration function)
    {
        ValidateExactArity(node, function.Parameters.Count);

        for (int i = 0; i < node.Arguments.Count; i++)
        {
            AstType actualType = GetResultType(node.Arguments[i]);
            AstType expectedType = function.Parameters[i].Type;
            if (actualType != expectedType)
            {
                throw new SemanticException(
                    $"Argument {i + 1} of function '{node.Name}' must have type '{SemanticContext.FormatType(expectedType)}', got '{SemanticContext.FormatType(actualType)}'",
                    node.Arguments[i].Position);
            }
        }

        node.ResultType = function.ReturnType;
    }

    private static void CheckBuiltinCall(CallExpression node, BuiltinFunctionKind builtin)
    {
        node.ResultType = builtin switch
        {
            BuiltinFunctionKind.Print => CheckPrintCall(node),
            BuiltinFunctionKind.ReadInt => CheckZeroArgBuiltin(node, AstType.Int),
            BuiltinFunctionKind.ReadDouble => CheckZeroArgBuiltin(node, AstType.Double),
            BuiltinFunctionKind.Abs => CheckAbsCall(node),
            BuiltinFunctionKind.Min or BuiltinFunctionKind.Max => CheckMinMaxCall(node),
            BuiltinFunctionKind.ToInt => CheckConversionCall(node, "toInt", AstType.Double, AstType.Int),
            BuiltinFunctionKind.ToDouble => CheckConversionCall(node, "toDouble", AstType.Int, AstType.Double),
            _ => throw new SemanticException($"Unsupported builtin function '{builtin}'", node.Position),
        };
    }

    private static AstType CheckZeroArgBuiltin(CallExpression node, AstType returnType)
    {
        ValidateExactArity(node, 0);
        return returnType;
    }

    private static AstType CheckPrintCall(CallExpression node)
    {
        ValidateExactArity(node, 1);
        AstType argType = GetResultType(node.Arguments[0]);
        if (!SemanticContext.IsValueType(argType))
        {
            throw new SemanticException(
                $"Function 'print' expects a value of type 'int', 'double', or 'bool', got '{SemanticContext.FormatType(argType)}'",
                node.Arguments[0].Position);
        }

        return AstType.Void;
    }

    private static AstType CheckAbsCall(CallExpression node)
    {
        ValidateExactArity(node, 1);
        AstType argType = GetResultType(node.Arguments[0]);
        if (!SemanticContext.IsNumericType(argType))
        {
            throw new SemanticException(
                $"Function 'abs' expects a numeric argument, got '{SemanticContext.FormatType(argType)}'",
                node.Arguments[0].Position);
        }

        return argType;
    }

    private static AstType CheckMinMaxCall(CallExpression node)
    {
        if (node.Arguments.Count < 2)
        {
            throw new SemanticException(
                $"Function '{node.Name}' expects at least 2 arguments, got {node.Arguments.Count}",
                node.Position);
        }

        AstType firstType = GetResultType(node.Arguments[0]);
        if (!SemanticContext.IsNumericType(firstType))
        {
            throw new SemanticException(
                $"Function '{node.Name}' expects numeric arguments, got '{SemanticContext.FormatType(firstType)}'",
                node.Arguments[0].Position);
        }

        for (int i = 1; i < node.Arguments.Count; i++)
        {
            AstType argType = GetResultType(node.Arguments[i]);
            if (argType != firstType)
            {
                throw new SemanticException(
                    $"All arguments of '{node.Name}' must have matching numeric type '{SemanticContext.FormatType(firstType)}', got '{SemanticContext.FormatType(argType)}'",
                    node.Arguments[i].Position);
            }
        }

        return firstType;
    }

    private static AstType CheckConversionCall(
        CallExpression node,
        string name,
        AstType expectedArgType,
        AstType returnType)
    {
        ValidateExactArity(node, 1);
        AstType argType = GetResultType(node.Arguments[0]);
        if (argType != expectedArgType)
        {
            string article = expectedArgType == AstType.Int ? "an" : "a";
            throw new SemanticException(
                $"Function '{name}' expects {article} '{SemanticContext.FormatType(expectedArgType)}' argument, got '{SemanticContext.FormatType(argType)}'",
                node.Arguments[0].Position);
        }

        return returnType;
    }
}