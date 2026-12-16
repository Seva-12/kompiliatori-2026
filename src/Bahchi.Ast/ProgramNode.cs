namespace Bahchi.Ast;

public sealed class ProgramNode : AstNode
{
    public ProgramNode(MainFunction mainFunction, IReadOnlyList<FunctionDeclaration>? functions = null)
    {
        MainFunction = mainFunction;
        Functions = functions ?? [];
    }

    public MainFunction MainFunction { get; }

    public IReadOnlyList<FunctionDeclaration> Functions { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}