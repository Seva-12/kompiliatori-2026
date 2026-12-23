using Bahchi.Ast;
using Bahchi.Execution;
using Bahchi.Semantics;

using ProgramParser = Bahchi.Parser.Parser;

namespace Bahchi;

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
            error.WriteLine("Usage: Bahchi <source-file>");
            return 1;
        }

        try
        {
            string code = File.ReadAllText(args[0]);
            ProgramParser parser = new(code);
            ProgramNode program = parser.ParseProgram();
            SemanticAnalyzer.Analyze(program);

            ConsoleEnvironment environment = new(input, output);
            AstEvaluator evaluator = new(environment);
            evaluator.Evaluate(program);

            return 0;
        }
        catch (SemanticException exception)
        {
            error.WriteLine($"Semantic error: {exception.Message}");
            return 1;
        }
        catch (Exception exception) when (exception is IOException
            or FormatException
            or ArithmeticException
            or InvalidOperationException
            or UnauthorizedAccessException)
        {
            error.WriteLine(exception.Message);
            return 1;
        }
    }
}