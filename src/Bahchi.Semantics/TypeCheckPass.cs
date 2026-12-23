using Bahchi.Ast;

namespace Bahchi.Semantics;

public sealed class TypeCheckPass(
    IReadOnlyDictionary<string, FunctionDeclaration> functions) : AbstractPass
{
    private readonly List<Dictionary<string, BahchiType>> _scopes = [new(StringComparer.Ordinal)];
    private BahchiType _returnType = BahchiType.Void;
    private int _loopDepth;

    public override void Visit(MainFunction node)
    {
        _scopes.Clear();
        _scopes.Add(new(StringComparer.Ordinal));
        _returnType = BahchiType.Void;
        _loopDepth = 0;
        base.Visit(node);
    }

    public override void Visit(FunctionDeclaration node)
    {
        _scopes.Clear();
        _scopes.Add(new(StringComparer.Ordinal));
        foreach (FunctionParameter parameter in node.Parameters)
        {
            _scopes[0].Add(parameter.Name, parameter.Type);
        }

        _returnType = node.ReturnType;
        _loopDepth = 0;

        base.Visit(node);

        if (node.ReturnsValue && !AlwaysReturns(node.Body))
        {
            throw new SemanticException($"Function '{node.Name}' must return a value.");
        }
    }

    public override void Visit(BlockStatement node)
    {
        PushScope();
        base.Visit(node);
        PopScope();
    }

    public override void Visit(IfStatement node)
    {
        node.Condition.Accept(this);
        RequireType(node.Condition, BahchiType.Bool);

        node.ThenBranch.Accept(this);
        node.ElseBranch?.Accept(this);
    }

    public override void Visit(WhileStatement node)
    {
        node.Condition.Accept(this);
        RequireType(node.Condition, BahchiType.Bool);

        _loopDepth++;
        try
        {
            node.Body.Accept(this);
        }
        finally
        {
            _loopDepth--;
        }
    }

    public override void Visit(ForStatement node)
    {
        PushScope();
        try
        {
            node.Initializer?.Accept(this);

            if (node.Condition != null)
            {
                node.Condition.Accept(this);
                RequireType(node.Condition, BahchiType.Bool);
            }

            node.Update?.Accept(this);

            _loopDepth++;
            try
            {
                node.Body.Accept(this);
            }
            finally
            {
                _loopDepth--;
            }
        }
        finally
        {
            PopScope();
        }
    }

    public override void Visit(BreakStatement node)
    {
        if (_loopDepth == 0)
        {
            throw new SemanticException("Break is only allowed inside a loop.");
        }
    }

    public override void Visit(VariableExpression node)
    {
        if (!TryLookupVariable(node.Name, out BahchiType type))
        {
            throw new SemanticException($"Variable '{node.Name}' is not declared.");
        }

        node.InferredType = type;
    }

    public override void Visit(VariableDeclaration node)
    {
        if (_scopes[^1].ContainsKey(node.Name))
        {
            throw new SemanticException($"Variable '{node.Name}' is already declared.");
        }

        base.Visit(node);
        RequireType(node.Initializer, node.Type);
        _scopes[^1].Add(node.Name, node.Type);
    }

    public override void Visit(AssignmentStatement node)
    {
        if (!TryLookupVariable(node.Name, out BahchiType type))
        {
            throw new SemanticException($"Variable '{node.Name}' is not declared.");
        }

        base.Visit(node);
        RequireType(node.Value, type);
    }

    public override void Visit(IntLiteral node)
    {
        node.InferredType = BahchiType.Int;
    }

    public override void Visit(DoubleLiteral node)
    {
        node.InferredType = BahchiType.Double;
    }

    public override void Visit(BooleanLiteral node)
    {
        node.InferredType = BahchiType.Bool;
    }

    public override void Visit(ReadExpression node)
    {
        node.InferredType = node.Type;
    }

    public override void Visit(BinaryExpression node)
    {
        base.Visit(node);

        switch (node.Op)
        {
            case BinaryOperator.Add:
            case BinaryOperator.Subtract:
            case BinaryOperator.Multiply:
            case BinaryOperator.Divide:
                BahchiType numericType = RequireNumericType(node.Left);
                RequireType(node.Right, numericType);
                node.InferredType = numericType;
                break;

            case BinaryOperator.Modulo:
                RequireType(node.Left, BahchiType.Int);
                RequireType(node.Right, BahchiType.Int);
                node.InferredType = BahchiType.Int;
                break;

            case BinaryOperator.Equal:
            case BinaryOperator.NotEqual:
            case BinaryOperator.Less:
            case BinaryOperator.LessEqual:
            case BinaryOperator.Greater:
            case BinaryOperator.GreaterEqual:
                RequireType(node.Right, RequireNumericType(node.Left));
                node.InferredType = BahchiType.Bool;
                break;

            case BinaryOperator.And:
            case BinaryOperator.Or:
                RequireType(node.Left, BahchiType.Bool);
                RequireType(node.Right, BahchiType.Bool);
                node.InferredType = BahchiType.Bool;
                break;

            default:
                throw new InvalidOperationException($"Unknown operator {node.Op}.");
        }
    }

    public override void Visit(UnaryExpression node)
    {
        base.Visit(node);

        switch (node.Op)
        {
            case UnaryOperator.Plus:
            case UnaryOperator.Minus:
                node.InferredType = RequireNumericType(node.Operand);
                break;

            case UnaryOperator.Not:
                RequireType(node.Operand, BahchiType.Bool);
                node.InferredType = BahchiType.Bool;
                break;

            default:
                throw new InvalidOperationException($"Unknown operator {node.Op}.");
        }
    }

    public override void Visit(AbsExpression node)
    {
        base.Visit(node);
        RequireType(node.Argument, BahchiType.Int);
        node.InferredType = BahchiType.Int;
    }

    public override void Visit(MinMaxExpression node)
    {
        base.Visit(node);

        foreach (Expression argument in node.Arguments)
        {
            RequireType(argument, BahchiType.Int);
        }

        node.InferredType = BahchiType.Int;
    }

    public override void Visit(PrintStatement node)
    {
        base.Visit(node);

        if (node.Value.InferredType is not (BahchiType.Int or BahchiType.Double))
        {
            throw new SemanticException("Print expects a numeric value.");
        }
    }

    public override void Visit(FunctionCallExpression node)
    {
        if (!functions.TryGetValue(node.Name, out FunctionDeclaration? function))
        {
            throw new SemanticException($"Function '{node.Name}' is not declared.");
        }

        if (node.Arguments.Count != function.Parameters.Count)
        {
            throw new SemanticException(
                $"Function '{node.Name}' expects {function.Parameters.Count} arguments, but got {node.Arguments.Count}.");
        }

        base.Visit(node);

        for (int i = 0; i < node.Arguments.Count; i++)
        {
            RequireType(node.Arguments[i], function.Parameters[i].Type);
        }

        node.InferredType = function.ReturnType;
    }

    public override void Visit(ReturnStatement node)
    {
        if (node.Value == null)
        {
            if (_returnType != BahchiType.Void)
            {
                throw new SemanticException("Function must return a value.");
            }
        }
        else
        {
            if (_returnType == BahchiType.Void)
            {
                throw new SemanticException("Void function cannot return a value.");
            }

            base.Visit(node);
            RequireType(node.Value, _returnType);
        }
    }

    public override void Visit(NumericConversionExpression node)
    {
        base.Visit(node);

        BahchiType sourceType = node.TargetType switch
        {
            BahchiType.Double => BahchiType.Int,
            BahchiType.Int => BahchiType.Double,
            _ => throw new InvalidOperationException("Invalid conversion target."),
        };

        RequireType(node.Argument, sourceType);
        node.InferredType = node.TargetType;
    }

    private void PushScope() => _scopes.Add(new(StringComparer.Ordinal));

    private void PopScope() => _scopes.RemoveAt(_scopes.Count - 1);

    private bool TryLookupVariable(string name, out BahchiType type)
    {
        for (int i = _scopes.Count - 1; i >= 0; i--)
        {
            if (_scopes[i].TryGetValue(name, out type))
            {
                return true;
            }
        }

        type = default;
        return false;
    }

    private static void RequireType(Expression expression, BahchiType expectedType)
    {
        if (expression.InferredType != expectedType)
        {
            throw new SemanticException(
                $"Expected {expectedType}, got {expression.InferredType}.");
        }
    }

    private static BahchiType RequireNumericType(Expression expression)
    {
        return expression.InferredType switch
        {
            BahchiType.Int => BahchiType.Int,
            BahchiType.Double => BahchiType.Double,
            _ => throw new SemanticException("Expected numeric expression."),
        };
    }

    private static bool AlwaysReturns(IReadOnlyList<Statement> statements)
    {
        return statements.Any(AlwaysReturns);
    }

    private static bool AlwaysReturns(Statement statement)
    {
        return statement switch
        {
            ReturnStatement => true,
            BlockStatement block => AlwaysReturns(block.Statements),
            IfStatement ifStmt => ifStmt.ElseBranch != null
                && AlwaysReturns(ifStmt.ThenBranch)
                && AlwaysReturns(ifStmt.ElseBranch),
            _ => false,
        };
    }
}