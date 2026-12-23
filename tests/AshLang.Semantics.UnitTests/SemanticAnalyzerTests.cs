using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;

using AshParser = AshLang.Parser.Parser;

namespace AshLang.Semantics.UnitTests;

public class SemanticAnalyzerTests
{
    public static TheoryData<string> ValidPrograms()
    {
        return new TheoryData<string>
        {
            "func maz() -> int { return 0; }",
            """
            func maz() -> int {
                int x;
                if (1 < 2) {
                    x = 10;
                } else {
                    x = 20;
                }
                return x;
            }
            """,
            """
            func maz() -> int {
                int x;
                if (true) {
                    x = 10;
                } else {
                    return 0;
                }
                return x;
            }
            """,
            """
            func isEven(int n) -> bool {
                if (n == 0) {
                    return true;
                } else {
                    return isOdd(n - 1);
                }
            }

            func isOdd(int n) -> bool {
                if (n == 0) {
                    return false;
                } else {
                    return isEven(n - 1);
                }
            }

            func maz() -> int {
                print(isEven(4));
                return 0;
            }
            """,
            """
            func maz() -> int {
                double a = toDouble(5);
                double b = 2.5;
                int c = toInt(a / b);
                print(min(a, b, 1.0));
                print(max(1, 2, c));
                print(abs(-3.5));
                print(c % 2 == 0);
                return 0;
            }
            """,
            """
            func maz() -> int {
                for (int i = 0; i < 5; i = i + 1) {
                    if (i == 2) {
                        continue;
                    }
                    if (i == 4) {
                        break;
                    }
                    print(i);
                }
                return 0;
            }
            """,
            """
            func abs(int x) -> int {
                return x + 1;
            }

            func maz() -> int {
                int abs = 5;
                print(abs(abs));
                return 0;
            }
            """,
        };
    }

    public static TheoryData<string> InvalidPrograms()
    {
        return new TheoryData<string>
        {
            // Entry point and function declarations
            "func other() -> int { return 0; }",
            "func maz() -> void { return; }",
            "func maz() -> double { return 0.0; }",
            "func maz() -> bool { return true; }",
            "func maz(int x) -> int { return x; }",
            "func f() -> int { return 1; } func f() -> int { return 2; } func maz() -> int { return f(); }",
            "func f(int x, int x) -> int { return x; } func maz() -> int { return 0; }",

            // Variables and scopes (including in uncalled functions)
            "func maz() -> int { print(x); return 0; }",
            "func maz() -> int { x = 5; return 0; }",
            "func maz() -> int { int x = 1; int x = 2; return x; }",
            "func f(int x) -> int { int x = 2; return x; } func maz() -> int { return 0; }",
            "func maz() -> int { { int x = 1; } print(x); return 0; }",
            "func maz() -> int { for (int i = 0; i < 3; i = i + 1) { print(i); } print(i); return 0; }",
            "func readOuter() -> int { return x; } func maz() -> int { int x = 10; return readOuter(); }",
            "func maz() -> int { int x; print(x); return 0; }",
            "func maz() -> int { int x; if (true) { x = 1; } print(x); return 0; }",
            "func maz() -> int { int x; while (true) { x = 1; break; } print(x); return 0; }",
            "func unused() -> int { int x; return x; } func maz() -> int { return 0; }",

            // Implicit conversions forbidden (int <-> double, numeric <-> bool)
            "func maz() -> int { double d = 1; return 0; }",
            "func maz() -> int { int x = 1.5; return 0; }",
            "func maz() -> int { int x = true; return 0; }",
            "func maz() -> int { bool b = 1; return 0; }",
            "func maz() -> int { bool b = 0.0; return 0; }",
            "func maz() -> int { print(1 + 2.5); return 0; }",
            "func maz() -> int { print(1.5 - 1); return 0; }",
            "func maz() -> int { print(1 == 1.0); return 0; }",
            "func maz() -> int { print(1 < 2.0); return 0; }",
            "func maz() -> int { print(1 == true); return 0; }",
            "func maz() -> int { print(true + false); return 0; }",
            "func maz() -> int { print(-true); return 0; }",
            "func maz() -> int { print(!1); return 0; }",
            "func maz() -> int { print(!1.5); return 0; }",
            "func maz() -> int { print(1 && 2); return 0; }",
            "func maz() -> int { print(true || 0); return 0; }",
            "func maz() -> int { print(true ^ 1); return 0; }",
            "func maz() -> int { print(true < false); return 0; }",

            // Operator '%' allowed only for int, forbidden for double/bool
            "func maz() -> int { print(5.0 % 2.0); return 0; }",
            "func maz() -> int { print(5 % 2.0); return 0; }",
            "func maz() -> int { print(true % false); return 0; }",

            // Builtin and user function calls
            "func maz() -> int { print(unknown(1)); return 0; }",
            "func f(int a) -> int { return a; } func maz() -> int { return f(1, 2); }",
            "func f(int a) -> int { return a; } func maz() -> int { return f(1.5); }",
            "func f() -> void { } func maz() -> int { int x = f(); return x; }",
            "func maz() -> int { print(1 + print(2)); return 0; }",
            "func maz() -> int { print(print(1)); return 0; }",
            "func maz() -> int { print(); return 0; }",
            "func maz() -> int { print(readInt(1)); return 0; }",
            "func maz() -> int { print(readDouble(1)); return 0; }",
            "func maz() -> int { print(abs(true)); return 0; }",
            "func maz() -> int { print(min(1)); return 0; }",
            "func maz() -> int { print(max(1.5)); return 0; }",
            "func maz() -> int { print(min(1, 2.5)); return 0; }",
            "func maz() -> int { print(max(true, false)); return 0; }",
            "func maz() -> int { print(toInt(5)); return 0; }",
            "func maz() -> int { print(toInt(true)); return 0; }",
            "func maz() -> int { print(toDouble(5.5)); return 0; }",
            "func maz() -> int { print(toDouble(false)); return 0; }",

            // Control-flow conditions, break/continue, return paths
            "func maz() -> int { if (1) { print(1); } return 0; }",
            "func maz() -> int { if (1.0) { print(1); } return 0; }",
            "func maz() -> int { while (1) { break; } return 0; }",
            "func maz() -> int { for (int i = 0; i; i = i + 1) { print(i); } return 0; }",
            "func maz() -> int { break; return 0; }",
            "func maz() -> int { continue; return 0; }",
            "func maz() -> int { if (true) { break; } return 0; }",
            "func maz() -> int { if (true) { continue; } return 0; }",
            "func maz() -> int { return; }",
            "func maz() -> int { return 1.5; }",
            "func maz() -> int { return true; }",
            "func f() -> void { return 1; } func maz() -> int { f(); return 0; }",
            "func maz() -> int { }",
            "func f(bool c) -> int { if (c) { return 1; } } func maz() -> int { return 0; }",
            "func f(bool c) -> int { while (c) { return 1; } } func maz() -> int { return 0; }",
            "func unused() -> int { return 1 + 2.5; } func maz() -> int { return 0; }",
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void AnalyzeAcceptsValidPrograms(string code)
    {
        ProgramNode program = Parse(code);
        SemanticAnalyzer analyzer = new();

        Exception? exception = Record.Exception(() => analyzer.Analyze(program));

        Assert.Null(exception);
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void AnalyzeRejectsSemanticErrors(string code)
    {
        ProgramNode program = Parse(code);
        SemanticAnalyzer analyzer = new();

        SemanticException exception = Assert.Throws<SemanticException>(() => analyzer.Analyze(program));

        Assert.True(exception.Line >= 1);
        Assert.True(exception.Column >= 1);
    }

    [Fact]
    public void AnalyzePopulatesComputedAstAttributes()
    {
        string code = """
            func scale(int x) -> double {
                return toDouble(x) * 1.5;
            }

            func maz() -> int {
                int n = 4;
                double d = scale(n);
                for (int i = 0; i < n; i = i + 1) {
                    if (i == 2) {
                        break;
                    }
                    continue;
                }
                print(d);
                return n;
            }
            """;

        ProgramNode program = Parse(code);
        SemanticAnalyzer analyzer = new();
        analyzer.Analyze(program);

        FunctionDeclaration scaleFunc = program.Functions[0];
        FunctionDeclaration mazFunc = program.Functions[1];

        Assert.Same(mazFunc, program.EntryPoint);

        ReturnStatement scaleReturn = Assert.IsType<ReturnStatement>(scaleFunc.Body.Items[0]);
        Assert.Same(scaleFunc, scaleReturn.EnclosingFunction);
        BinaryExpression multiply = Assert.IsType<BinaryExpression>(scaleReturn.Expression);
        Assert.Equal(AstType.Double, multiply.ResultType);

        CallExpression toDoubleCall = Assert.IsType<CallExpression>(multiply.Left);
        Assert.Equal(BuiltinFunctionKind.ToDouble, toDoubleCall.ResolvedBuiltin);
        Assert.Null(toDoubleCall.ResolvedFunction);
        Assert.Equal(AstType.Double, toDoubleCall.ResultType);

        VariableExpression paramUse = Assert.IsType<VariableExpression>(toDoubleCall.Arguments[0]);
        Assert.Same(scaleFunc.Parameters[0], paramUse.ResolvedDeclaration);
        Assert.Equal(AstType.Int, paramUse.ResultType);

        VariableDeclaration nDecl = Assert.IsType<VariableDeclaration>(mazFunc.Body.Items[0]);
        VariableDeclaration dDecl = Assert.IsType<VariableDeclaration>(mazFunc.Body.Items[1]);
        CallExpression scaleCall = Assert.IsType<CallExpression>(dDecl.Initializer);
        Assert.Same(scaleFunc, scaleCall.ResolvedFunction);
        Assert.Null(scaleCall.ResolvedBuiltin);
        Assert.Equal(AstType.Double, scaleCall.ResultType);

        VariableExpression nArg = Assert.IsType<VariableExpression>(scaleCall.Arguments[0]);
        Assert.Same(nDecl, nArg.ResolvedDeclaration);

        ForStatement forStmt = Assert.IsType<ForStatement>(mazFunc.Body.Items[2]);
        IfStatement ifStmt = Assert.IsType<IfStatement>(forStmt.Body.Items[0]);
        BreakStatement breakStmt = Assert.IsType<BreakStatement>(ifStmt.ThenBranch.Items[0]);
        ContinueStatement continueStmt = Assert.IsType<ContinueStatement>(forStmt.Body.Items[1]);
        Assert.Same(forStmt, breakStmt.TargetLoop);
        Assert.Same(forStmt, continueStmt.TargetLoop);

        ExpressionStatement printStmt = Assert.IsType<ExpressionStatement>(mazFunc.Body.Items[3]);
        CallExpression printCall = Assert.IsType<CallExpression>(printStmt.Expression);
        Assert.Equal(BuiltinFunctionKind.Print, printCall.ResolvedBuiltin);
        Assert.Equal(AstType.Void, printCall.ResultType);
    }

    private static ProgramNode Parse(string code)
    {
        AshParser parser = new(code);
        return parser.ParseProgram();
    }
}