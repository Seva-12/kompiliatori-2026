using Bahchi.Ast;

namespace Bahchi.Execution;

public sealed class AstEvaluator(IEnvironment environment) : IAstVisitor
{
    private readonly Stack<Value> _stack = new();
    private readonly Dictionary<string, FunctionDeclaration> _functions = new(StringComparer.Ordinal);
    private List<Dictionary<string, Value>> _scopes = [new(StringComparer.Ordinal)];
    private bool _returnRequested;
    private Value? _returnValue;
    private bool _breakRequested;

    public void Evaluate(ProgramNode program)
    {
        _stack.Clear();
        _functions.Clear();
        _scopes = [new(StringComparer.Ordinal)];
        _returnRequested = false;
        _returnValue = null;
        _breakRequested = false;
        program.Accept(this);
    }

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
            if (_returnRequested)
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
        Value value = _stack.Pop();

        if (value.Type == BahchiType.Double)
        {
            environment.WriteDouble(value.AsDouble);
        }
        else
        {
            environment.WriteInt(value.AsInt);
        }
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

    public void Visit(BlockStatement node)
    {
        _scopes.Add(new(StringComparer.Ordinal));
        try
        {
            foreach (Statement statement in node.Statements)
            {
                statement.Accept(this);
                if (_returnRequested || _breakRequested)
                {
                    break;
                }
            }
        }
        finally
        {
            _scopes.RemoveAt(_scopes.Count - 1);
        }
    }

    public void Visit(IfStatement node)
    {
        node.Condition.Accept(this);
        bool condition = _stack.Pop().AsBool;

        if (condition)
        {
            node.ThenBranch.Accept(this);
        }
        else
        {
            node.ElseBranch?.Accept(this);
        }
    }

    public void Visit(WhileStatement node)
    {
        while (true)
        {
            node.Condition.Accept(this);
            bool condition = _stack.Pop().AsBool;
            if (!condition)
            {
                break;
            }

            _breakRequested = false;
            node.Body.Accept(this);

            if (_returnRequested || _breakRequested)
            {
                _breakRequested = false;
                break;
            }
        }
    }

    public void Visit(ForStatement node)
    {
        _scopes.Add(new(StringComparer.Ordinal));
        try
        {
            node.Initializer?.Accept(this);

            while (true)
            {
                if (node.Condition != null)
                {
                    node.Condition.Accept(this);
                    bool condition = _stack.Pop().AsBool;
                    if (!condition)
                    {
                        break;
                    }
                }

                _breakRequested = false;
                node.Body.Accept(this);

                if (_returnRequested || _breakRequested)
                {
                    _breakRequested = false;
                    break;
                }

                node.Update?.Accept(this);
            }
        }
        finally
        {
            _scopes.RemoveAt(_scopes.Count - 1);
        }
    }

    public void Visit(BreakStatement node)
    {
        _breakRequested = true;
    }

    public void Visit(IntLiteral node) => _stack.Push(Value.FromInt(node.Value));

    public void Visit(DoubleLiteral node) => _stack.Push(Value.FromDouble(node.Value));

    public void Visit(BooleanLiteral node) => _stack.Push(Value.FromBool(node.Value));

    public void Visit(BinaryExpression node)
    {
        if (node.Op == BinaryOperator.And)
        {
            node.Left.Accept(this);
            bool leftBool = _stack.Pop().AsBool;
            if (!leftBool)
            {
                _stack.Push(Value.FromBool(false));
                return;
            }

            node.Right.Accept(this);
            bool rightBool = _stack.Pop().AsBool;
            _stack.Push(Value.FromBool(rightBool));
            return;
        }

        if (node.Op == BinaryOperator.Or)
        {
            node.Left.Accept(this);
            bool leftBool = _stack.Pop().AsBool;
            if (leftBool)
            {
                _stack.Push(Value.FromBool(true));
                return;
            }

            node.Right.Accept(this);
            bool rightBool = _stack.Pop().AsBool;
            _stack.Push(Value.FromBool(rightBool));
            return;
        }

        node.Left.Accept(this);
        node.Right.Accept(this);

        Value right = _stack.Pop();
        Value left = _stack.Pop();

        if (left.Type != right.Type)
        {
            throw new InvalidOperationException("Operand types must match.");
        }

        if (left.Type == BahchiType.Double)
        {
            _stack.Push(EvaluateDoubleBinary(node.Op, left.AsDouble, right.AsDouble));
            return;
        }

        Value result = node.Op switch
        {
            BinaryOperator.Add => Value.FromInt(checked(left.AsInt + right.AsInt)),
            BinaryOperator.Subtract => Value.FromInt(checked(left.AsInt - right.AsInt)),
            BinaryOperator.Multiply => Value.FromInt(checked(left.AsInt * right.AsInt)),
            BinaryOperator.Divide => Value.FromInt(checked(left.AsInt / right.AsInt)),
            BinaryOperator.Modulo => Value.FromInt(checked(left.AsInt % right.AsInt)),
            BinaryOperator.Equal => Value.FromBool(left.AsInt == right.AsInt),
            BinaryOperator.NotEqual => Value.FromBool(left.AsInt != right.AsInt),
            BinaryOperator.Less => Value.FromBool(left.AsInt < right.AsInt),
            BinaryOperator.LessEqual => Value.FromBool(left.AsInt <= right.AsInt),
            BinaryOperator.Greater => Value.FromBool(left.AsInt > right.AsInt),
            BinaryOperator.GreaterEqual => Value.FromBool(left.AsInt >= right.AsInt),
            _ => throw new InvalidOperationException(),
        };

        _stack.Push(result);
    }

    public void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
        Value operand = _stack.Pop();

        Value result = node.Op switch
        {
            UnaryOperator.Plus when operand.Type == BahchiType.Double
                => Value.FromDouble(operand.AsDouble),
            UnaryOperator.Minus when operand.Type == BahchiType.Double
                => Value.FromDouble(-operand.AsDouble),
            UnaryOperator.Plus => Value.FromInt(operand.AsInt),
            UnaryOperator.Minus => Value.FromInt(checked(-operand.AsInt)),
            UnaryOperator.Not => Value.FromBool(!operand.AsBool),
            _ => throw new InvalidOperationException(),
        };

        _stack.Push(result);
    }

    public void Visit(ReadExpression node)
    {
        Value value = node.Type switch
        {
            BahchiType.Int => Value.FromInt(environment.ReadInt()),
            BahchiType.Double => Value.FromDouble(environment.ReadDouble()),
            _ => throw new InvalidOperationException("Invalid read type."),
        };

        _stack.Push(value);
    }

    public void Visit(AbsExpression node)
    {
        node.Argument.Accept(this);
        _stack.Push(Value.FromInt(Math.Abs(_stack.Pop().AsInt)));
    }

    public void Visit(NumericConversionExpression node)
    {
        node.Argument.Accept(this);
        Value argument = _stack.Pop();

        Value result = node.TargetType switch
        {
            BahchiType.Double => Value.FromDouble(argument.AsInt),
            BahchiType.Int => Value.FromInt(checked((int)argument.AsDouble)),
            _ => throw new InvalidOperationException("Invalid conversion target."),
        };

        _stack.Push(result);
    }

    public void Visit(MinMaxExpression node)
    {
        if (node.Arguments.Count == 0)
        {
            throw new InvalidOperationException("Expected at least one argument.");
        }

        node.Arguments[0].Accept(this);
        int result = _stack.Pop().AsInt;

        for (int i = 1; i < node.Arguments.Count; i++)
        {
            node.Arguments[i].Accept(this);
            int value = _stack.Pop().AsInt;
            result = node.IsMin ? Math.Min(result, value) : Math.Max(result, value);
        }

        _stack.Push(Value.FromInt(result));
    }

    public void Visit(VariableExpression node)
    {
        if (!TryLookupVariable(node.Name, out Value value))
        {
            throw new InvalidOperationException($"Variable '{node.Name}' is not declared.");
        }

        _stack.Push(value);
    }

    public void Visit(VariableDeclaration node)
    {
        if (_scopes[^1].ContainsKey(node.Name))
        {
            throw new InvalidOperationException($"Variable '{node.Name}' is already declared.");
        }

        node.Initializer.Accept(this);
        Value value = _stack.Pop();
        if (value.Type != node.Type)
        {
            throw new InvalidOperationException(
                $"Cannot initialize variable '{node.Name}' of type {node.Type} with {value.Type}.");
        }

        _scopes[^1].Add(node.Name, value);
    }

    public void Visit(AssignmentStatement node)
    {
        if (!TryAssignVariable(node.Name, out BahchiType type))
        {
            throw new InvalidOperationException($"Variable '{node.Name}' is not declared.");
        }

        node.Value.Accept(this);
        Value value = _stack.Pop();
        if (value.Type != type)
        {
            throw new InvalidOperationException(
                $"Cannot assign {value.Type} to variable '{node.Name}' of type {type}.");
        }

        AssignVariable(node.Name, value);
    }

    public void Visit(FunctionDeclaration node)
    {
        if (LanguageFunctions.IsReservedName(node.Name))
        {
            throw new InvalidOperationException($"Function name '{node.Name}' is reserved.");
        }

        if (_functions.ContainsKey(node.Name))
        {
            throw new InvalidOperationException($"Function '{node.Name}' is already declared.");
        }

        if (node.Parameters.Select(parameter => parameter.Name).Distinct(StringComparer.Ordinal).Count() != node.Parameters.Count)
        {
            throw new InvalidOperationException($"Function '{node.Name}' has duplicate parameter names.");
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
        Value? result = InvokeFunction(node, requiresValue: true);
        if (result == null)
        {
            throw new InvalidOperationException("Function must return a value.");
        }

        _stack.Push(result.Value);
    }

    private static Value EvaluateDoubleBinary(BinaryOperator op, double left, double right)
    {
        return op switch
        {
            BinaryOperator.Add => Value.FromDouble(left + right),
            BinaryOperator.Subtract => Value.FromDouble(left - right),
            BinaryOperator.Multiply => Value.FromDouble(left * right),
            BinaryOperator.Divide when right == 0.0 => throw new DivideByZeroException(),
            BinaryOperator.Divide => Value.FromDouble(left / right),
            BinaryOperator.Equal => Value.FromBool(left == right),
            BinaryOperator.NotEqual => Value.FromBool(left != right),
            BinaryOperator.Less => Value.FromBool(left < right),
            BinaryOperator.LessEqual => Value.FromBool(left <= right),
            BinaryOperator.Greater => Value.FromBool(left > right),
            BinaryOperator.GreaterEqual => Value.FromBool(left >= right),
            _ => throw new InvalidOperationException($"Invalid double operator {op}."),
        };
    }

    private bool TryLookupVariable(string name, out Value value)
    {
        for (int i = _scopes.Count - 1; i >= 0; i--)
        {
            if (_scopes[i].TryGetValue(name, out value))
            {
                return true;
            }
        }

        value = default;
        return false;
    }

    private bool TryAssignVariable(string name, out BahchiType type)
    {
        for (int i = _scopes.Count - 1; i >= 0; i--)
        {
            if (_scopes[i].TryGetValue(name, out Value value))
            {
                type = value.Type;
                return true;
            }
        }

        type = default;
        return false;
    }

    private void AssignVariable(string name, Value value)
    {
        for (int i = _scopes.Count - 1; i >= 0; i--)
        {
            if (_scopes[i].ContainsKey(name))
            {
                _scopes[i][name] = value;
                return;
            }
        }

        throw new InvalidOperationException($"Variable '{name}' is not declared.");
    }

    private Value? InvokeFunction(FunctionCallExpression node, bool requiresValue)
    {
        if (!_functions.TryGetValue(node.Name, out FunctionDeclaration? function))
        {
            throw new InvalidOperationException($"Function '{node.Name}' is not declared.");
        }

        if (node.Arguments.Count != function.Parameters.Count)
        {
            throw new InvalidOperationException($"Function '{node.Name}' expects {function.Parameters.Count} arguments, but got {node.Arguments.Count}.");
        }

        if (requiresValue && !function.ReturnsValue)
        {
            throw new InvalidOperationException("Void function cannot return a value to an expression.");
        }

        List<Value> arguments = [];

        for (int i = 0; i < node.Arguments.Count; i++)
        {
            node.Arguments[i].Accept(this);
            Value value = _stack.Pop();

            if (value.Type != function.Parameters[i].Type)
            {
                throw new InvalidOperationException("Incorrect argument type.");
            }

            arguments.Add(value);
        }

        List<Dictionary<string, Value>> previousScopes = _scopes;
        bool previousReturnRequested = _returnRequested;
        Value? previousReturnValue = _returnValue;
        bool previousBreakRequested = _breakRequested;

        _scopes = [new(StringComparer.Ordinal)];
        for (int i = 0; i < function.Parameters.Count; i++)
        {
            _scopes[0].Add(function.Parameters[i].Name, arguments[i]);
        }

        _returnRequested = false;
        _returnValue = null;
        _breakRequested = false;

        try
        {
            foreach (Statement statement in function.Body)
            {
                statement.Accept(this);
                if (_returnRequested)
                {
                    break;
                }
            }

            if (function.ReturnsValue && _returnValue == null)
            {
                throw new InvalidOperationException("Function must return a value.");
            }
            else if (!function.ReturnsValue && _returnValue != null)
            {
                throw new InvalidOperationException("Void function cannot return a value.");
            }

            if (_returnValue is Value returnValue && returnValue.Type != function.ReturnType)
            {
                throw new InvalidOperationException("Incorrect return type.");
            }

            return _returnValue;
        }
        finally
        {
            _scopes = previousScopes;
            _returnRequested = previousReturnRequested;
            _returnValue = previousReturnValue;
            _breakRequested = previousBreakRequested;
        }
    }
}