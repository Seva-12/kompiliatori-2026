using Bahchi.Ast;

namespace Bahchi.Execution.UnitTests;

public class AstEvaluatorTests
{
    public static TheoryData<Expression, int> ExpressionCases()
    {
        return new TheoryData<Expression, int>
        {
            { new IntLiteral(42), 42 },
            { new UnaryExpression(UnaryOperator.Minus, new IntLiteral(5)), -5 },
            { new UnaryExpression(UnaryOperator.Plus, new IntLiteral(5)), 5 },
            { Binary(BinaryOperator.Add, 2, 3), 5 },
            { Binary(BinaryOperator.Subtract, 10, 4), 6 },
            { Binary(BinaryOperator.Multiply, 6, 7), 42 },
            { Binary(BinaryOperator.Divide, 10, 3), 3 },
            { Binary(BinaryOperator.Modulo, 10, 3), 1 },
            { new AbsExpression(new IntLiteral(-7)), 7 },
            { new MinMaxExpression([new IntLiteral(3), new IntLiteral(8)], isMin: true), 3 },
            { new MinMaxExpression([new IntLiteral(3), new IntLiteral(8)], isMin: false), 8 },
            { new MinMaxExpression([new IntLiteral(5)], isMin: true), 5 },
            { new MinMaxExpression([new IntLiteral(5)], isMin: false), 5 },
            { new MinMaxExpression([new IntLiteral(8), new IntLiteral(-3), new IntLiteral(5)], isMin: true), -3 },
            { new MinMaxExpression([new IntLiteral(8), new IntLiteral(-3), new IntLiteral(5)], isMin: false), 8 },
            {
                // 2 + 3 * 4 = 14 — проверяем, что AST уже расставлен по приоритетам.
                Binary(
                    BinaryOperator.Add,
                    new IntLiteral(2),
                    Binary(BinaryOperator.Multiply, 3, 4)),
                14
            },
        };
    }

    public static TheoryData<Expression, Type> ErrorCases()
    {
        return new TheoryData<Expression, Type>
        {
            { Binary(BinaryOperator.Divide, 10, 0), typeof(DivideByZeroException) },
            { Binary(BinaryOperator.Modulo, 10, 0), typeof(DivideByZeroException) },
            { Binary(BinaryOperator.Multiply, int.MaxValue, 2), typeof(OverflowException) },
            { Binary(BinaryOperator.Add, int.MaxValue, 1), typeof(OverflowException) },
            { Binary(BinaryOperator.Divide, int.MinValue, -1), typeof(OverflowException) },
            { Binary(BinaryOperator.Modulo, int.MinValue, -1), typeof(OverflowException) },
            { new UnaryExpression(UnaryOperator.Minus, new IntLiteral(int.MinValue)), typeof(OverflowException) },
            { new AbsExpression(new IntLiteral(int.MinValue)), typeof(OverflowException) },
        };
    }

    public static TheoryData<bool, bool, bool> InvalidFunctionCallCases()
    {
        return new TheoryData<bool, bool, bool>
        {
            { true, false, false },
            { false, true, false },
            { false, false, true },
        };
    }

    [Theory]
    [MemberData(nameof(ExpressionCases))]
    public void EvaluateExpression_ProducesExpectedValue(Expression expression, int expected)
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = ProgramWithStatement(
            new PrintStatement(expression));

        evaluator.Evaluate(program);

        Assert.Equal([expected], env.Outputs);
    }

    [Fact]
    public void ExpressionStatement_EvaluatesButDoesNotPrint()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = ProgramWithStatement(
            new ExpressionStatement(Binary(BinaryOperator.Add, 2, 3)));

        evaluator.Evaluate(program);

        Assert.Empty(env.Outputs);
    }

    [Fact]
    public void Statements_AreExecutedInOrder()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new PrintStatement(new IntLiteral(1)),
            new ExpressionStatement(new IntLiteral(999)),
            new PrintStatement(new IntLiteral(2)),
            new PrintStatement(new IntLiteral(3)),
        ]));

        evaluator.Evaluate(program);

        Assert.Equal([1, 2, 3], env.Outputs);
    }

    [Fact]
    public void ReadExpression_PullsValueFromEnvironment()
    {
        FakeEnvironment env = new(21);
        AstEvaluator evaluator = new(env);

        ProgramNode program = ProgramWithStatement(
            new PrintStatement(Binary(
                BinaryOperator.Multiply,
                ReadExpression.Instance,
                new IntLiteral(2))));

        evaluator.Evaluate(program);

        Assert.Equal([42], env.Outputs);
    }

    [Fact]
    public void BinaryExpression_EvaluatesLeftToRight()
    {
        // read() - read() при вводе "10\n3" должно дать 7,
        // а не -7 — это проверяет порядок вычисления.
        FakeEnvironment env = new(10, 3);
        AstEvaluator evaluator = new(env);

        ProgramNode program = ProgramWithStatement(
            new PrintStatement(Binary(
                BinaryOperator.Subtract,
                ReadExpression.Instance,
                ReadExpression.Instance)));

        evaluator.Evaluate(program);

        Assert.Equal([7], env.Outputs);
    }

    [Theory]
    [MemberData(nameof(ErrorCases))]
    public void EvaluateExpression_ThrowsOnError(Expression expression, Type expectedType)
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = ProgramWithStatement(new PrintStatement(expression));

        Exception? exception = Record.Exception(() => evaluator.Evaluate(program));

        Assert.IsType(expectedType, exception);
    }

    [Fact]
    public void NestedExpressionProducesExpectedValue()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = ProgramWithStatement(
            new PrintStatement(
                Binary(
                    BinaryOperator.Add,
                    Binary(BinaryOperator.Multiply, 2, 3),
                    new AbsExpression(new IntLiteral(-4)))));

        evaluator.Evaluate(program);

        Assert.Equal([10], env.Outputs);
    }

    [Fact]
    public void VariableDeclarationStoresValue()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new VariableDeclaration("x", new IntLiteral(5)),
            new PrintStatement(new VariableExpression("x")),
        ]));

        evaluator.Evaluate(program);

        Assert.Equal([5], env.Outputs);
    }

    [Fact]
    public void AssignmentUpdatesVariableValue()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new VariableDeclaration("x", new IntLiteral(5)),
            new AssignmentStatement("x", Binary(BinaryOperator.Add, new VariableExpression("x"), new IntLiteral(3))),
            new PrintStatement(new VariableExpression("x")),
        ]));

        evaluator.Evaluate(program);

        Assert.Equal([8], env.Outputs);
    }

    [Fact]
    public void ReadUndeclaredVariableThrowsException()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = ProgramWithStatement(new PrintStatement(new VariableExpression("x")));

        Assert.Throws<InvalidOperationException>(() => evaluator.Evaluate(program));

        Assert.Empty(env.Outputs);
    }

    [Fact]
    public void VariableRedeclarationThrowsException()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new VariableDeclaration("x", new IntLiteral(5)),
            new VariableDeclaration("x", new IntLiteral(10)),
        ]));

        Assert.Throws<InvalidOperationException>(() => evaluator.Evaluate(program));

        Assert.Empty(env.Outputs);
    }

    [Fact]
    public void AssignUndeclaredVariableThrowsException()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new AssignmentStatement("x", new IntLiteral(10)),
        ]));

        Assert.Throws<InvalidOperationException>(() => evaluator.Evaluate(program));

        Assert.Empty(env.Outputs);
    }

    [Fact]
    public void SelfInitializationThrowsException()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new VariableDeclaration("x", Binary(BinaryOperator.Add, new VariableExpression("x"), new IntLiteral(1))),
        ]));

        Assert.Throws<InvalidOperationException>(() => evaluator.Evaluate(program));

        Assert.Empty(env.Outputs);
    }

    [Fact]
    public void FunctionCallReturnsExpectedValue()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        FunctionDeclaration function = new(
            "getFive",
            true,
            [],
            [new ReturnStatement(new IntLiteral(5))]);

        ProgramNode program = new(
            new MainFunction(
            [
                new PrintStatement(new FunctionCallExpression("getFive", [])),
            ]),
            [function]);

        evaluator.Evaluate(program);

        Assert.Equal([5], env.Outputs);
    }

    [Fact]
    public void VoidFunctionAcceptsParameter()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        FunctionDeclaration function = new(
            "show",
            false,
            ["x"],
            [
                new PrintStatement(new VariableExpression("x")),
                new ReturnStatement(null),
                new PrintStatement(new IntLiteral(99)),
            ]);

        ProgramNode program = new(
            new MainFunction(
            [
                new ExpressionStatement(
                    new FunctionCallExpression("show", [new IntLiteral(10)])),
            ]),
            [function]);

        evaluator.Evaluate(program);

        Assert.Equal([10], env.Outputs);
    }

    [Theory]
    [MemberData(nameof(InvalidFunctionCallCases))]
    public void InvalidFunctionCallThrowsException(
        bool returnsValue,
        bool hasReturnValue,
        bool requiresValue)
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        FunctionDeclaration function = new(
            "f",
            returnsValue,
            [],
            [new ReturnStatement(hasReturnValue ? new IntLiteral(5) : null)]);

        FunctionCallExpression call = new("f", []);

        Statement statement = requiresValue
            ? new PrintStatement(call)
            : new ExpressionStatement(call);

        ProgramNode program = new(
            new MainFunction([statement]),
            [function]);

        Assert.Throws<InvalidOperationException>(() => evaluator.Evaluate(program));
        Assert.Empty(env.Outputs);
    }

    [Fact]
    public void EvaluateDoesNotPreserveVariablesBetweenPrograms()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode first = ProgramWithStatement(
            new VariableDeclaration("x", new IntLiteral(5)));

        ProgramNode second = ProgramWithStatement(
            new PrintStatement(new VariableExpression("x")));

        evaluator.Evaluate(first);

        Assert.Throws<InvalidOperationException>(() => evaluator.Evaluate(second));
        Assert.Empty(env.Outputs);
    }

    [Fact]
    public void EvaluateDoesNotPreserveFunctionsBetweenPrograms()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        FunctionDeclaration function = new(
            "f",
            true,
            [],
            [new ReturnStatement(new IntLiteral(5))]);

        ProgramNode first = new(new MainFunction([]), [function]);

        ProgramNode second = ProgramWithStatement(
            new PrintStatement(new FunctionCallExpression("f", [])));

        evaluator.Evaluate(first);

        Assert.Throws<InvalidOperationException>(() => evaluator.Evaluate(second));
        Assert.Empty(env.Outputs);
    }

    [Fact]
    public void EvaluateDoesNotPreserveReturnStateBetweenPrograms()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode first = ProgramWithStatement(new ReturnStatement(null));

        ProgramNode second = new(new MainFunction(
        [
            new PrintStatement(new IntLiteral(1)),
            new PrintStatement(new IntLiteral(2)),
        ]));

        evaluator.Evaluate(first);

        evaluator.Evaluate(second);

        Assert.Equal([1, 2], env.Outputs);
    }

    private static BinaryExpression Binary(BinaryOperator op, int left, int right)
    {
        return Binary(op, new IntLiteral(left), new IntLiteral(right));
    }

    private static BinaryExpression Binary(BinaryOperator op, Expression left, Expression right)
    {
        return new BinaryExpression(left, op, right);
    }

    private static ProgramNode ProgramWithStatement(Statement statement)
    {
        return new ProgramNode(new MainFunction([statement]));
    }
}