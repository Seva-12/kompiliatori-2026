namespace Bahchi.Ast;

/// <summary>
/// Корневой узел программы. Содержит объявление функции main.
/// </summary>
public sealed class ProgramNode : AstNode
{
    public ProgramNode(MainFunction mainFunction)
    {
        MainFunction = mainFunction;
    }

    public MainFunction MainFunction { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}