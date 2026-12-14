namespace Bahchi.Ast;

/// <summary>
/// Выражение abs(argument): абсолютное значение.
/// </summary>
public sealed class AbsExpression : Expression
{
    public AbsExpression(Expression argument)
    {
        Argument = argument;
    }

    public Expression Argument { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}