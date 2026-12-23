using Bahchi.Ast;

namespace Bahchi.Semantics;

public sealed class FunctionRegistrationPass : AbstractPass
{
    private readonly Dictionary<string, FunctionDeclaration> _functions = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, FunctionDeclaration> Functions => _functions;

    public override void Visit(ProgramNode node)
    {
        foreach (FunctionDeclaration function in node.Functions)
        {
            function.Accept(this);
        }
    }

    public override void Visit(FunctionDeclaration node)
    {
        if (LanguageFunctions.IsReservedName(node.Name))
        {
            throw new SemanticException($"Function name '{node.Name}' is reserved.");
        }

        if (_functions.ContainsKey(node.Name))
        {
            throw new SemanticException($"Function '{node.Name}' is already declared.");
        }

        if (node.Parameters.Select(parameter => parameter.Name).Distinct(StringComparer.Ordinal).Count() != node.Parameters.Count)
        {
            throw new SemanticException($"Function '{node.Name}' has duplicate parameter names.");
        }

        _functions.Add(node.Name, node);
    }
}