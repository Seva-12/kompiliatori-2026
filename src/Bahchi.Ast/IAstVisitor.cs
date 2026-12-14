namespace Bahchi.Ast;

/// <summary>
/// Интерфейс посетителя узлов AST.
/// </summary>
public interface IAstVisitor
{
    void Visit(ProgramNode node);

    void Visit(MainFunction node);

    void Visit(PrintStatement node);

    void Visit(ExpressionStatement node);

    void Visit(IntLiteral node);

    void Visit(BinaryExpression node);

    void Visit(UnaryExpression node);

    void Visit(ReadExpression node);

    void Visit(AbsExpression node);

    void Visit(MinMaxExpression node);
}