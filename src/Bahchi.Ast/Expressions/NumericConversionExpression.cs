namespace Bahchi.Ast;

public sealed class NumericConversionExpression : Expression
{
    public NumericConversionExpression(Expression argument, BahchiType targetType)
    {
        Argument = argument;
        TargetType = targetType;
    }

    public Expression Argument { get; }

    public BahchiType TargetType { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}