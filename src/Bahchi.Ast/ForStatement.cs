namespace Bahchi.Ast;

public sealed class ForStatement : Statement
{
    public ForStatement(
        Statement? initializer,
        Expression? condition,
        Statement? update,
        Statement body)
    {
        Initializer = initializer;
        Condition = condition;
        Update = update;
        Body = body;
    }

    public Statement? Initializer { get; }

    public Expression? Condition { get; }

    public Statement? Update { get; }

    public Statement Body { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}