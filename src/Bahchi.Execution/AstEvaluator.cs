using Bahchi.Ast;

namespace Bahchi.Execution;

public sealed class AstEvaluator(IEnvironment environment) : IAstVisitor
{
    private readonly Stack<int> _stack = new();

    private readonly Dictionary<string, FunctionDeclaration> _functions = new(StringComparer.Ordinal);

    private readonly HashSet<string> _activeFunctions = new(StringComparer.Ordinal);

    private Dictionary<string, int> _variables = new(StringComparer.Ordinal);

    private bool _returnRequested;

    private int? _returnValue;

    public void Evaluate(ProgramNode program) => program.Accept(this);

    public void Visit(ProgramNode node)
    {
        foreach (FunctionDeclaration function in node.Functions)
        {
            function.Accept(this);
        }

        node.MainFunction.Accept(this);
    }

    public void Visit(MainFunction node)
    {
        foreach (Statement statement in node.Body)
        {
            statement.Accept(this);

            if (_returnRequested == true)
            {
                break;
            }
        }

        if (_returnValue != null)
        {
            throw new InvalidOperationException("Main function cannot return a value.");
        }
    }

    public void Visit(PrintStatement node)
    {
        node.Value.Accept(this);
        environment.WriteInt(_stack.Pop());
    }

    public void Visit(ExpressionStatement node)
    {
        if (node.Expression is FunctionCallExpression call)
        {
            InvokeFunction(call, requiresValue: false);
            return;
        }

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
        if (node.Arguments.Count == 0)
        {
            throw new InvalidOperationException("Expected at least one argument.");
        }

        node.Arguments[0].Accept(this);
        int result = _stack.Pop();

        for (int i = 1; i < node.Arguments.Count; i++)
        {
            node.Arguments[i].Accept(this);
            int value = _stack.Pop();
            result = node.IsMin ? Math.Min(result, value) : Math.Max(result, value);
        }

        _stack.Push(result);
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

    public void Visit(FunctionDeclaration node)
    {
        if (node.Name is "main" or "abs" or "min" or "max")
        {
            throw new InvalidOperationException($"Function name '{node.Name}' is reserved.");
        }

        if (_functions.ContainsKey(node.Name))
        {
            throw new InvalidOperationException($"Function '{node.Name}' is already declared.");
        }

        if (node.Parameters.Distinct(StringComparer.Ordinal).Count() != node.Parameters.Count)
        {
            throw new InvalidOperationException($"Duplicate parameter name.");
        }

        _functions.Add(node.Name, node);
    }

    public void Visit(ReturnStatement node)
    {
        if (node.Value != null)
        {
            node.Value.Accept(this);
            _returnValue = _stack.Pop();
        }
        else
        {
            _returnValue = null;
        }

        _returnRequested = true;
    }

    public void Visit(FunctionCallExpression node)
    {
        int result = InvokeFunction(node, requiresValue: true)
            ?? throw new InvalidOperationException("Function must return a value.");
        _stack.Push(result);
    }

    private int? InvokeFunction(FunctionCallExpression node, bool requiresValue)
    {
        if (!_functions.TryGetValue(node.Name, out FunctionDeclaration? function))
        {
            throw new InvalidOperationException($"Function '{node.Name}' is not declared.");
        }

        if (node.Arguments.Count != function.Parameters.Count)
        {
            throw new InvalidOperationException($"Incorrect number of arguments.");
        }

        if (requiresValue && !function.ReturnsValue)
        {
            throw new InvalidOperationException($"Void function cannot return a value to an expression.");
        }

        List<int> arguments = [];

        foreach (Expression argument in node.Arguments)
        {
            argument.Accept(this);
            arguments.Add(_stack.Pop());
        }

        Dictionary<string, int> localVariables = new(StringComparer.Ordinal);

        for (int i = 0; i < function.Parameters.Count; ++i)
        {
            if (!localVariables.TryAdd(function.Parameters[i], arguments[i]))
            {
                throw new InvalidOperationException($"Duplicate parameter name.");
            }
        }

        Dictionary<string, int> previousVariables = _variables;
        bool previousReturnRequested = _returnRequested;
        int? previousReturnValue = _returnValue;

        if (!_activeFunctions.Add(node.Name))
        {
            throw new InvalidOperationException($"Recursive calls are not supported.");
        }

        _variables = localVariables;
        _returnRequested = false;
        _returnValue = null;

        try
        {
            foreach (Statement statement in function.Body)
            {
                statement.Accept(this);
                if (_returnRequested == true)
                {
                    break;
                }
            }

            if (function.ReturnsValue == true && _returnValue == null)
            {
                throw new InvalidOperationException($"Function must return a value.");
            }
            else if (function.ReturnsValue == false && _returnValue != null)
            {
                throw new InvalidOperationException($"Void function cannot return a value.");
            }

            return _returnValue;
        }
        finally
        {
            _variables = previousVariables;
            _returnRequested = previousReturnRequested;
            _returnValue = previousReturnValue;
            _activeFunctions.Remove(node.Name);
        }
    }
}