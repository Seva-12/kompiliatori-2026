namespace Bahchi.Ast;

public sealed class VariableDeclaration : Statement
{
    public VariableDeclaration(string name, Expression initializer)
    {
        Name = name;
        Initializer = initializer;
    }

    public string Name { get; }

    public Expression Initializer { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}