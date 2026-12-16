namespace Bahchi.Ast;

public abstract class Expression : AstNode
{
    public BahchiType? InferredType { get; set; }
}