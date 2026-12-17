namespace Bahchi.Ast;

public sealed class BooleanLiteral : Expression
{
    public BooleanLiteral(bool value)
    {
        Value = value;
    }

    public bool Value { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}