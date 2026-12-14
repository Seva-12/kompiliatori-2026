namespace Bahchi.Ast;

/// <summary>
/// Выражение read(): считывает целое число из стандартного ввода.
/// </summary>
public sealed class ReadExpression : Expression
{
    private ReadExpression()
    {
    }

    /// <summary>
    /// Единственный экземпляр (read() не имеет параметров).
    /// </summary>
    public static ReadExpression Instance { get; } = new();

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}