using AshLang.Ast;
using AshLang.Execution;
using AshLang.Lexer;

using AshParser = AshLang.Parser.Parser;

namespace AshLang;

public static class Program
{
    public static int Main(string[] args)
    {
        return Run(args, Console.In, Console.Out, Console.Error);
    }

    public static int Run(string[] args, TextReader input, TextWriter output, TextWriter error)
    {
        if (args.Length != 1 || string.IsNullOrEmpty(args[0]))
        {
            error.WriteLine("Usage: AshLang <source-file>");
            return 1;
        }

        try
        {
            string code = File.ReadAllText(args[0]);
            AshParser parser = new(code);
            ProgramNode program = parser.ParseProgram();
            TextEnvironment environment = new(input, output);
            AstEvaluator evaluator = new(environment);
            return evaluator.Evaluate(program);
        }
        catch (Exception ex) when (ex is LexerException
            or InvalidOperationException
            or ArithmeticException
            or FormatException
            or IOException
            or UnauthorizedAccessException)
        {
            error.WriteLine(ex.Message);
            return 1;
        }
    }
}