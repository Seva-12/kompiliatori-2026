namespace Bahchi.Ast;

/// <summary>
/// Объявление функции main: void main() { ... }
/// </summary>
public sealed class MainFunction : Declaration
{
    public MainFunction(IReadOnlyList<Statement> body)
    {
        Body = body;
    }

    public IReadOnlyList<Statement> Body { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}