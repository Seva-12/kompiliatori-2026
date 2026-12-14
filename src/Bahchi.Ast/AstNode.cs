namespace Bahchi.Ast;

/// <summary>
/// Базовый класс для всех узлов AST.
/// </summary>
public abstract class AstNode
{
    /// <summary>
    /// Принимает посетителя.
    /// </summary>
    public abstract void Accept(IAstVisitor visitor);
}