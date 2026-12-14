namespace Bahchi.Ast;

/// <summary>
/// Унарное выражение: op operand.
/// </summary>
public sealed class UnaryExpression : Expression
{
    public UnaryExpression(UnaryOperator op, Expression operand)
    {
        Op = op;
        Operand = operand;
    }

    public UnaryOperator Op { get; }

    public Expression Operand { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}