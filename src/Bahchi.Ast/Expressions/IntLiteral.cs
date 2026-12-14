namespace Bahchi.Ast;

/// <summary>
/// Целочисленный литерал.
/// </summary>
public sealed class IntLiteral : Expression
{
    public IntLiteral(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}