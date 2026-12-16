using Bahchi.Ast;

namespace Bahchi.Semantics;

public sealed class TypeCheckPass(
    IReadOnlyDictionary<string, FunctionDeclaration> functions) : AbstractPass
{
    private readonly Dictionary<string, BahchiType> _variables = new(StringComparer.Ordinal);

    private BahchiType _returnType = BahchiType.Void;

    private bool _hasReturn;

    public override void Visit(MainFunction node)
    {
        _variables.Clear();
        _returnType = BahchiType.Void;
        _hasReturn = false;
        base.Visit(node);
    }

    public override void Visit(FunctionDeclaration node)
    {
        _variables.Clear();
        _returnType = node.ReturnsValue ? BahchiType.Int : BahchiType.Void;
        _hasReturn = false;
        foreach (string parameter in node.Parameters)
        {
            _variables.Add(parameter, BahchiType.Int);
        }

        base.Visit(node);

        if (node.ReturnsValue && !_hasReturn)
        {
            throw new SemanticException($"Function '{node.Name}' must return a value.");
        }
    }

    public override void Visit(VariableExpression node)
    {
        if (!_variables.TryGetValue(node.Name, out BahchiType type))
        {
            throw new SemanticException($"Variable '{node.Name}' is not declared.");
        }

        node.InferredType = type;
    }

    public override void Visit(VariableDeclaration node)
    {
        if (_variables.ContainsKey(node.Name))
        {
            throw new SemanticException($"Variable '{node.Name}' is already declared.");
        }

        base.Visit(node);
        RequireType(node.Initializer, BahchiType.Int);
        _variables.Add(node.Name, BahchiType.Int);
    }

    public override void Visit(AssignmentStatement node)
    {
        if (!_variables.TryGetValue(node.Name, out BahchiType type))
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

    public override void Visit(ReadExpression node)
    {
        node.InferredType = BahchiType.Int;
    }

    public override void Visit(BinaryExpression node)
    {
        base.Visit(node);
        RequireType(node.Left, BahchiType.Int);
        RequireType(node.Right, BahchiType.Int);
        node.InferredType = BahchiType.Int;
    }

    public override void Visit(UnaryExpression node)
    {
        base.Visit(node);
        RequireType(node.Operand, BahchiType.Int);
        node.InferredType = BahchiType.Int;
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
        RequireType(node.Value, BahchiType.Int);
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

        foreach (Expression argument in node.Arguments)
        {
            RequireType(argument, BahchiType.Int);
        }

        node.InferredType = function.ReturnsValue ? BahchiType.Int : BahchiType.Void;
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

        _hasReturn = true;
    }

    private static void RequireType(Expression expression, BahchiType expectedType)
    {
        if (expression.InferredType != expectedType)
        {
            throw new SemanticException(
                $"Expected {expectedType}, got {expression.InferredType}.");
        }
    }
}