using Bahchi.Ast;

namespace Bahchi.Semantics;

public static class SemanticAnalyzer
{
    public static void Analyze(ProgramNode program)
    {
        FunctionRegistrationPass registration = new();
        program.Accept(registration);

        TypeCheckPass typeCheck = new(registration.Functions);
        program.Accept(typeCheck);
    }
}