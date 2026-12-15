using Bahchi.Ast;

namespace Bahchi.Execution;

public sealed class AstEvaluator(IEnvironment environment) : IAstVisitor
{
    private readonly Stack<int> _stack = new();

    private readonly Dictionary<string, int> _variables = new(StringComparer.Ordinal);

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

    public void Visit(VariableExpression node)
    {
        if (!_variables.TryGetValue(node.Name, out int value))
        {
            throw new InvalidOperationException($"Variable '{node.Name}' is not declared.");
        }

        _stack.Push(value);
    }

    public void Visit(VariableDeclaration node)
    {
        if (_variables.ContainsKey(node.Name))
        {
            throw new InvalidOperationException($"Variable '{node.Name}' is already declared.");
        }

        node.Initializer.Accept(this);

        int value = _stack.Pop();

        _variables.Add(node.Name, value);
    }

    public void Visit(AssignmentStatement node)
    {
        if (!_variables.ContainsKey(node.Name))
        {
            throw new InvalidOperationException($"Variable '{node.Name}' is not declared.");
        }

        node.Value.Accept(this);

        int value = _stack.Pop();

        _variables[node.Name] = value;
    }
}