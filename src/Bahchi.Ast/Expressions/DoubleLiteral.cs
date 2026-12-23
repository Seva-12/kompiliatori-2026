namespace Bahchi.Ast;

public sealed class DoubleLiteral : Expression
{
    public DoubleLiteral(double value)
    {
        Value = value;
    }

    public double Value { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}