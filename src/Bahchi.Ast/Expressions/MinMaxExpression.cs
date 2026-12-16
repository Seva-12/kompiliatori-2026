namespace Bahchi.Ast;

public sealed class MinMaxExpression : Expression
{
    public MinMaxExpression(IReadOnlyList<Expression> arguments, bool isMin)
    {
        Arguments = arguments;
        IsMin = isMin;
    }

    public IReadOnlyList<Expression> Arguments { get; }

    public bool IsMin { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}