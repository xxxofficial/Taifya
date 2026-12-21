using AshLang.Ast;
using AshLang.Ast.Declarations;
using AshLang.Ast.Expressions;
using AshLang.Ast.Statements;
using AshLang.Lexer;

using AshParser = AshLang.Parser.Parser;

namespace AshLang.Parser.UnitTests;

public class ParserTests
{
    public static TheoryData<string> ValidPrograms()
    {
        return new TheoryData<string>
        {
            "func maz() -> int { return 0; }",
            "func maz() -> int { return 67; } /* Ellie and Joel */",
            "func maz ( ) -> int { /* IPhone 67 */ return 4090 ; }",
            "/* Returns number */ func maz() -> int { return 0; }",
            "func maz() -> int { 67; return 0; }",
            "func maz() -> int { 4090; 5070; 9070; return 0; }",
            "func maz() -> int { -67; return 0; }",
            "func maz() -> int { +6900; return 0; }",
            "func maz() -> int { --1080; return 0; }",
            "func maz() -> int { int x = 10; int y; y = x + 5; return y; }",
            "func maz() -> int { { int x = 1; print(x); } return 0; }",
            "func add(int a, int b) -> int { return a + b; } func maz() -> int { return add(2, 3); }",
            "func log(int x) -> void { print(x); return; } func maz() -> int { log(42); return 0; }",
            "func empty() -> void { } func maz() -> int { empty(); return 0; }",
            "func maz() -> int { print(min(1, 2, 3, 4)); return 0; }",
        };
    }

    public static TheoryData<string> InvalidPrograms()
    {
        return new TheoryData<string>
        {
            "",
            "void maz() -> int { return 0; }",
            "func maz() int { return 0; }",
            "func maz( -> int { return 0; }",
            "func maz -> int { return 0; }",
            "func maz() -> int { return 4090; ",
            "func maz() -> int return 0; } ",
            "func maz() -> int ( return 1; } ",
            "func maz() -> int { return 0; ] ",
            "func maz() -> int [ print(-7); return 1; ] ",
            "func maz() -> int ( return 0; ) ",
            "func maz() -> int { return 0; } 5070",
            "func maz() -> int { 67 return 0; }",
            "func maz() -> int { return 67 }",
            "func maz() -> int { -; return 0; }",
            "func maz() -> int { +; return 0; }",
            "func maz() -> int { (4090 + 67; return 0; }",
            "func maz() -> int { (); return 0; }",
            "func maz() -> int { 5070 + ; return 0; }",
            "func maz() -> int { 1 - ; return 0; }",
            "func maz() -> int { print(max(4090 5070)); return 0; }",
            "func maz() -> int { print(\"six seven\"(6, 7)); return 0; }",
            "func maz() -> int { int = 5; return 0; }",
            "func maz() -> int { int x = ; return 0; }",
            "func maz() -> int { void x = 5; return 0; }",
            "func maz() -> int { int x = 1; x = ; return 0; }",
            "func maz() -> int { int x = 1; int y = 2; x = y = 3; return 0; }",
            "func f(int a,) -> int { return a; }",
            "func f(void a) -> int { return 0; }",
            "func f(a) -> int { return 0; }",
            "func maz() -> bool { return 0; }",
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void ParseProgramAcceptsValidPrograms(string code)
    {
        AshParser parser = new(code);

        Exception? exception = Record.Exception(() => parser.ParseProgram());

        Assert.Null(exception);
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void ParseProgramRejectsInvalidPrograms(string code)
    {
        AshParser parser = new(code);

        Exception? exception = Record.Exception(() => parser.ParseProgram());

        Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public void ParseProgramRejectsLexicalError()
    {
        AshParser parser = new("func maz() -> int { print(@); return 0; }");

        Assert.Throws<LexerException>(() => parser.ParseProgram());
    }

    [Fact]
    public void ParseProgramBuildsExpectedAstForFunctionsAndVariables()
    {
        string code = """
            func sum(int a, int b) -> int {
                int result = a + b * 2;
                return result;
            }
            func maz() -> int {
                int x;
                x = sum(1, 2);
                return x;
            }
            """;
        AshParser parser = new(code);

        ProgramNode program = parser.ParseProgram();

        Assert.Equal(2, program.Functions.Count);

        FunctionDeclaration sumFunction = program.Functions[0];
        Assert.Equal("sum", sumFunction.Name);
        Assert.Equal(AstType.Int, sumFunction.ReturnType);
        Assert.Equal(2, sumFunction.Parameters.Count);
        Assert.Equal("a", sumFunction.Parameters[0].Name);
        Assert.Equal("b", sumFunction.Parameters[1].Name);

        VariableDeclaration resultDecl = Assert.IsType<VariableDeclaration>(sumFunction.Body.Items[0]);
        Assert.Equal("result", resultDecl.Name);
        BinaryExpression add = Assert.IsType<BinaryExpression>(resultDecl.Initializer);
        Assert.Equal(BinaryOperator.Add, add.Operator);
        Assert.IsType<VariableExpression>(add.Left);
        BinaryExpression multiply = Assert.IsType<BinaryExpression>(add.Right);
        Assert.Equal(BinaryOperator.Multiply, multiply.Operator);

        FunctionDeclaration mazFunction = program.Functions[1];
        Assert.Equal("maz", mazFunction.Name);
        VariableDeclaration xDecl = Assert.IsType<VariableDeclaration>(mazFunction.Body.Items[0]);
        Assert.Null(xDecl.Initializer);
        AssignmentStatement xAssign = Assert.IsType<AssignmentStatement>(mazFunction.Body.Items[1]);
        Assert.Equal("x", xAssign.Name);
        CallExpression call = Assert.IsType<CallExpression>(xAssign.Value);
        Assert.Equal("sum", call.Name);
        Assert.Equal(2, call.Arguments.Count);
    }
}