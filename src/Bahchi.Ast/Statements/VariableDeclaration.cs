namespace Bahchi.Ast;

public sealed class VariableDeclaration : Statement
{
    public VariableDeclaration(string name, BahchiType type, Expression initializer)
    {
        Name = name;
        Type = type;
        Initializer = initializer;
    }

    public VariableDeclaration(string name, Expression initializer)
        : this(name, BahchiType.Int, initializer)
    {
    }

    public string Name { get; }

    public BahchiType Type { get; }

    public Expression Initializer { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}