namespace Bahchi.Ast;

public sealed class ReadExpression : Expression
{
    private ReadExpression(BahchiType type)
    {
        Type = type;
    }

    public static ReadExpression Instance { get; } = new(BahchiType.Int);

    public static ReadExpression DoubleInstance { get; } = new(BahchiType.Double);

    public BahchiType Type { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}