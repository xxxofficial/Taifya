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

        switch (node.Operator)
        {
            case UnaryOperator.Plus:
            case UnaryOperator.Minus:
                if (!SemanticContext.IsNumericType(operandType))
                {
                    throw new SemanticException(
                        $"Unary operator '{node.Operator}' requires a numeric operand, got '{SemanticContext.FormatType(operandType)}'",
                        node.Position);
                }

                node.ResultType = operandType;
                return;

            case UnaryOperator.Not:
                if (operandType != AstType.Bool)
                {
                    throw new SemanticException(
                        $"Logical operator '!' requires a 'bool' operand, got '{SemanticContext.FormatType(operandType)}'",
                        node.Position);
                }

                node.ResultType = AstType.Bool;
                return;

            default:
                throw new SemanticException($"Unsupported unary operator '{node.Operator}'", node.Position);
        }
    }

    public override void Visit(BinaryExpression node)
    {
        base.Visit(node);

        AstType leftType = GetResultType(node.Left);
        AstType rightType = GetResultType(node.Right);

        switch (node.Operator)
        {
            case BinaryOperator.Add:
            case BinaryOperator.Subtract:
            case BinaryOperator.Multiply:
            case BinaryOperator.Divide:
                if (!SemanticContext.IsNumericType(leftType) || leftType != rightType)
                {
                    throw new SemanticException(
                        $"Arithmetic operator '{node.Operator}' requires matching numeric operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                        node.Position);
                }

                node.ResultType = leftType;
                return;

            case BinaryOperator.Modulo:
                if (leftType != AstType.Int || rightType != AstType.Int)
                {
                    throw new SemanticException(
                        $"Operator '%' is only allowed for 'int' operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                        node.Position);
                }

                node.ResultType = AstType.Int;
                return;

            case BinaryOperator.Less:
            case BinaryOperator.LessOrEqual:
            case BinaryOperator.Greater:
            case BinaryOperator.GreaterOrEqual:
                if (!SemanticContext.IsNumericType(leftType) || leftType != rightType)
                {
                    throw new SemanticException(
                        $"Comparison operator '{node.Operator}' requires matching numeric operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                        node.Position);
                }

                node.ResultType = AstType.Bool;
                return;

            case BinaryOperator.Equal:
            case BinaryOperator.NotEqual:
                if (!SemanticContext.IsValueType(leftType) || leftType != rightType)
                {
                    throw new SemanticException(
                        $"Equality operator '{node.Operator}' requires matching value operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                        node.Position);
                }

                node.ResultType = AstType.Bool;
                return;

            case BinaryOperator.And:
            case BinaryOperator.Or:
            case BinaryOperator.Xor:
                if (leftType != AstType.Bool || rightType != AstType.Bool)
                {
                    throw new SemanticException(
                        $"Logical operator '{node.Operator}' requires 'bool' operands, got '{SemanticContext.FormatType(leftType)}' and '{SemanticContext.FormatType(rightType)}'",
                        node.Position);
                }

                node.ResultType = AstType.Bool;
                return;

            default:
                throw new SemanticException($"Unsupported binary operator '{node.Operator}'", node.Position);
        }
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
        switch (builtin)
        {
            case BuiltinFunctionKind.Print:
                ValidateExactArity(node, 1);
                AstType printArgType = GetResultType(node.Arguments[0]);
                if (!SemanticContext.IsValueType(printArgType))
                {
                    throw new SemanticException(
                        $"Function 'print' expects a value of type 'int', 'double', or 'bool', got '{SemanticContext.FormatType(printArgType)}'",
                        node.Arguments[0].Position);
                }

                node.ResultType = AstType.Void;
                return;

            case BuiltinFunctionKind.ReadInt:
                ValidateExactArity(node, 0);
                node.ResultType = AstType.Int;
                return;

            case BuiltinFunctionKind.ReadDouble:
                ValidateExactArity(node, 0);
                node.ResultType = AstType.Double;
                return;

            case BuiltinFunctionKind.Abs:
                ValidateExactArity(node, 1);
                AstType absArgType = GetResultType(node.Arguments[0]);
                if (!SemanticContext.IsNumericType(absArgType))
                {
                    throw new SemanticException(
                        $"Function 'abs' expects a numeric argument, got '{SemanticContext.FormatType(absArgType)}'",
                        node.Arguments[0].Position);
                }

                node.ResultType = absArgType;
                return;

            case BuiltinFunctionKind.Min:
            case BuiltinFunctionKind.Max:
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

                node.ResultType = firstType;
                return;

            case BuiltinFunctionKind.ToInt:
                ValidateExactArity(node, 1);
                AstType toIntArgType = GetResultType(node.Arguments[0]);
                if (toIntArgType != AstType.Double)
                {
                    throw new SemanticException(
                        $"Function 'toInt' expects a 'double' argument, got '{SemanticContext.FormatType(toIntArgType)}'",
                        node.Arguments[0].Position);
                }

                node.ResultType = AstType.Int;
                return;

            case BuiltinFunctionKind.ToDouble:
                ValidateExactArity(node, 1);
                AstType toDoubleArgType = GetResultType(node.Arguments[0]);
                if (toDoubleArgType != AstType.Int)
                {
                    throw new SemanticException(
                        $"Function 'toDouble' expects an 'int' argument, got '{SemanticContext.FormatType(toDoubleArgType)}'",
                        node.Arguments[0].Position);
                }

                node.ResultType = AstType.Double;
                return;

            default:
                throw new SemanticException($"Unsupported builtin function '{builtin}'", node.Position);
        }
    }
}