namespace Bahchi.Ast;

public sealed class FunctionDeclaration : Declaration
{
    public FunctionDeclaration(string name, bool returnsValue, IReadOnlyList<string> parameters, IReadOnlyList<Statement> body)
    {
        Name = name;
        ReturnsValue = returnsValue;
        Parameters = parameters;
        Body = body;
    }

    public string Name { get; }

    public bool ReturnsValue { get; }

    public IReadOnlyList<string> Parameters { get; }

    public IReadOnlyList<Statement> Body { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}