using Bahchi.Ast;

namespace Bahchi.Execution;

/// <summary>
/// Выполняет AST, вычисляя выражения стековым методом.
/// </summary>
public sealed class AstEvaluator(IEnvironment environment) : IAstVisitor
{
    private readonly Stack<int> _stack = new();

    public void Evaluate(ProgramNode program) => program.Accept(this);

    public void Visit(ProgramNode node) => node.MainFunction.Accept(this);

    public void Visit(MainFunction node)
    {
        foreach (Statement statement in node.Body)
        {
            statement.Accept(this);
        }
    }

    public void Visit(PrintStatement node)
    {
        node.Value.Accept(this);
        environment.WriteInt(_stack.Pop());
    }

    public void Visit(ExpressionStatement node)
    {
        node.Expression.Accept(this);
        _stack.Pop();
    }

    public void Visit(IntLiteral node) => _stack.Push(node.Value);

    public void Visit(BinaryExpression node)
    {
        // По спецификации операнды вычисляются слева направо.
        node.Left.Accept(this);
        node.Right.Accept(this);

        int right = _stack.Pop();
        int left = _stack.Pop();

        int result = node.Op switch
        {
            BinaryOperator.Add => checked(left + right),
            BinaryOperator.Subtract => checked(left - right),
            BinaryOperator.Multiply => checked(left * right),
            BinaryOperator.Divide => checked(left / right),
            BinaryOperator.Modulo => checked(left % right),
            _ => throw new InvalidOperationException(),
        };

        _stack.Push(result);
    }

    public void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
        int operand = _stack.Pop();

        int result = node.Op switch
        {
            UnaryOperator.Plus => operand,
            UnaryOperator.Minus => checked(-operand),
            _ => throw new InvalidOperationException(),
        };

        _stack.Push(result);
    }

    public void Visit(ReadExpression node) => _stack.Push(environment.ReadInt());

    public void Visit(AbsExpression node)
    {
        node.Argument.Accept(this);

        // Math.Abs(int.MinValue) бросает OverflowException — соответствует спецификации.
        _stack.Push(Math.Abs(_stack.Pop()));
    }

    public void Visit(MinMaxExpression node)
    {
        node.Left.Accept(this);
        node.Right.Accept(this);

        int right = _stack.Pop();
        int left = _stack.Pop();

        _stack.Push(node.IsMin ? Math.Min(left, right) : Math.Max(left, right));
    }
}