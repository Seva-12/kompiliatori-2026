namespace Bahchi.Ast;

/// <summary>
/// Выражение min(left, right) или max(left, right).
/// </summary>
public sealed class MinMaxExpression : Expression
{
    public MinMaxExpression(Expression left, Expression right, bool isMin)
    {
        Left = left;
        Right = right;
        IsMin = isMin;
    }

    public Expression Left { get; }

    public Expression Right { get; }

    /// <summary>
    /// true — min, false — max.
    /// </summary>
    public bool IsMin { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}