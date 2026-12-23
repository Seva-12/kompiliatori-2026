namespace Bahchi.Ast;

public interface IAstVisitor
{
    void Visit(ProgramNode node);

    void Visit(MainFunction node);

    void Visit(PrintStatement node);

    void Visit(ExpressionStatement node);

    void Visit(IntLiteral node);

    void Visit(DoubleLiteral node);

    void Visit(BooleanLiteral node);

    void Visit(BinaryExpression node);

    void Visit(UnaryExpression node);

    void Visit(ReadExpression node);

    void Visit(AbsExpression node);

    void Visit(MinMaxExpression node);

    void Visit(VariableExpression node);

    void Visit(VariableDeclaration node);

    void Visit(AssignmentStatement node);

    void Visit(FunctionDeclaration node);

    void Visit(FunctionCallExpression node);

    void Visit(ReturnStatement node);

    void Visit(BlockStatement node);

    void Visit(IfStatement node);

    void Visit(WhileStatement node);

    void Visit(ForStatement node);

    void Visit(BreakStatement node);

    void Visit(NumericConversionExpression node);
}