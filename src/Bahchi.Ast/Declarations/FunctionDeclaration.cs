namespace Bahchi.Ast;

public sealed class FunctionDeclaration : Declaration
{
    public FunctionDeclaration(
        string name,
        BahchiType returnType,
        IReadOnlyList<FunctionParameter> parameters,
        IReadOnlyList<Statement> body)
    {
        Name = name;
        ReturnType = returnType;
        Parameters = parameters;
        Body = body;
    }

    public string Name { get; }

    public BahchiType ReturnType { get; }

    public bool ReturnsValue => ReturnType != BahchiType.Void;

    public IReadOnlyList<FunctionParameter> Parameters { get; }

    public IReadOnlyList<Statement> Body { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}