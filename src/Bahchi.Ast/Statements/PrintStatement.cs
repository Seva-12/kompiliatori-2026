namespace Bahchi.Ast;

/// <summary>
/// Инструкция print(expression);
/// </summary>
public sealed class PrintStatement : Statement
{
    public PrintStatement(Expression value)
    {
        Value = value;
    }

    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}