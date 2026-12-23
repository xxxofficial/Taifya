using AshLang.Ast;

namespace AshLang.Semantics;

public sealed class SemanticAnalyzer
{
    public void Analyze(ProgramNode program)
    {
        SemanticContext context = new();
        AbstractPass[] passes =
        [
            new FunctionRegistrationPass(context),
            new NameResolutionPass(context),
            new TypeCheckingPass(),
            new ControlFlowPass(),
        ];

        foreach (AbstractPass pass in passes)
        {
            program.Accept(pass);
        }
    }
}