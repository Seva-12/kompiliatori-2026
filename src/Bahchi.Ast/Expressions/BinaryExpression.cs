namespace Bahchi.Ast;

/// <summary>
/// Бинарное выражение: left op right.
/// </summary>
public sealed class BinaryExpression : Expression
{
    public BinaryExpression(Expression left, BinaryOperator op, Expression right)
    {
        Left = left;
        Op = op;
        Right = right;
    }

    public Expression Left { get; }

    public BinaryOperator Op { get; }

    public Expression Right { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}