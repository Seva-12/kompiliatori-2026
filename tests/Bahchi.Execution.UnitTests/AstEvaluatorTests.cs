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
            BahchiType.Int,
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
            BahchiType.Void,
            [new FunctionParameter("x", BahchiType.Int)],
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
            returnsValue ? BahchiType.Int : BahchiType.Void,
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
            BahchiType.Int,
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

    [Fact]
    public void IfStatement_TakesThenBranchWhenConditionTrue()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = ProgramWithStatement(new IfStatement(
            new BooleanLiteral(true),
            new PrintStatement(new IntLiteral(1)),
            new PrintStatement(new IntLiteral(2))));

        evaluator.Evaluate(program);

        Assert.Equal([1], env.Outputs);
    }

    [Fact]
    public void IfStatement_TakesElseBranchWhenConditionFalse()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = ProgramWithStatement(new IfStatement(
            new BooleanLiteral(false),
            new PrintStatement(new IntLiteral(1)),
            new PrintStatement(new IntLiteral(2))));

        evaluator.Evaluate(program);

        Assert.Equal([2], env.Outputs);
    }

    [Fact]
    public void WhileStatement_ExecutesBodyUntilConditionFalse()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new VariableDeclaration("i", new IntLiteral(0)),
            new WhileStatement(
                new BinaryExpression(
                    new VariableExpression("i"),
                    BinaryOperator.Less,
                    new IntLiteral(3)),
                new BlockStatement(
                [
                    new PrintStatement(new VariableExpression("i")),
                    new AssignmentStatement("i", Binary(
                        BinaryOperator.Add,
                        new VariableExpression("i"),
                        new IntLiteral(1))),
                ])),
        ]));

        evaluator.Evaluate(program);

        Assert.Equal([0, 1, 2], env.Outputs);
    }

    [Fact]
    public void WhileStatement_BreakExitsLoop()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new VariableDeclaration("i", new IntLiteral(0)),
            new WhileStatement(
                new BooleanLiteral(true),
                new BlockStatement(
                [
                    new IfStatement(
                        Binary(BinaryOperator.Equal, new VariableExpression("i"), 2),
                        new BreakStatement(),
                        null),
                    new PrintStatement(new VariableExpression("i")),
                    new AssignmentStatement("i", Binary(
                        BinaryOperator.Add,
                        new VariableExpression("i"),
                        new IntLiteral(1))),
                ])),
        ]));

        evaluator.Evaluate(program);

        Assert.Equal([0, 1], env.Outputs);
    }

    [Fact]
    public void ForStatement_ExecutesInCorrectOrder()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new ForStatement(
                new VariableDeclaration("i", new IntLiteral(0)),
                Binary(BinaryOperator.Less, new VariableExpression("i"), 3),
                new AssignmentStatement("i", Binary(
                    BinaryOperator.Add,
                    new VariableExpression("i"),
                    new IntLiteral(1))),
                new PrintStatement(new VariableExpression("i"))),
        ]));

        evaluator.Evaluate(program);

        Assert.Equal([0, 1, 2], env.Outputs);
    }

    [Fact]
    public void AndShortCircuits_WhenLeftIsFalse()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        FunctionDeclaration boom = new(
            "boom",
            BahchiType.Int,
            [],
            [
                new PrintStatement(new IntLiteral(999)),
                new ReturnStatement(new IntLiteral(1)),
            ]);

        ProgramNode program = new(
            new MainFunction(
            [
                new ExpressionStatement(new BinaryExpression(
                    new BooleanLiteral(false),
                    BinaryOperator.And,
                    new BinaryExpression(
                        new FunctionCallExpression("boom", []),
                        BinaryOperator.Equal,
                        new IntLiteral(1)))),
                new PrintStatement(new IntLiteral(1)),
            ]),
            [boom]);

        evaluator.Evaluate(program);

        Assert.Equal([1], env.Outputs);
    }

    [Fact]
    public void OrShortCircuits_WhenLeftIsTrue()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        FunctionDeclaration boom = new(
            "boom",
            BahchiType.Int,
            [],
            [
                new PrintStatement(new IntLiteral(999)),
                new ReturnStatement(new IntLiteral(0)),
            ]);

        ProgramNode program = new(
            new MainFunction(
            [
                new ExpressionStatement(new BinaryExpression(
                    new BooleanLiteral(true),
                    BinaryOperator.Or,
                    new BinaryExpression(
                        new FunctionCallExpression("boom", []),
                        BinaryOperator.Equal,
                        new IntLiteral(1)))),
                new PrintStatement(new IntLiteral(1)),
            ]),
            [boom]);

        evaluator.Evaluate(program);

        Assert.Equal([1], env.Outputs);
    }

    [Fact]
    public void NestedBlock_AllowsShadowing()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        ProgramNode program = new(new MainFunction(
        [
            new VariableDeclaration("x", new IntLiteral(1)),
            new BlockStatement(
            [
                new VariableDeclaration("x", new IntLiteral(2)),
                new PrintStatement(new VariableExpression("x")),
            ]),
            new PrintStatement(new VariableExpression("x")),
        ]));

        evaluator.Evaluate(program);

        Assert.Equal([2, 1], env.Outputs);
    }

    [Fact]
    public void DirectRecursion_ComputesFactorial()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        FunctionDeclaration fact = new(
            "fact",
            BahchiType.Int,
            [new FunctionParameter("n", BahchiType.Int)],
            [
                new IfStatement(
                    Binary(BinaryOperator.LessEqual, new VariableExpression("n"), 1),
                    new ReturnStatement(new IntLiteral(1)),
                    null),
                new ReturnStatement(new BinaryExpression(
                    new VariableExpression("n"),
                    BinaryOperator.Multiply,
                    new FunctionCallExpression(
                        "fact",
                        [
                            Binary(BinaryOperator.Subtract, new VariableExpression("n"), 1),
                        ]))),
            ]);

        ProgramNode program = new(
            new MainFunction(
            [
                new PrintStatement(new FunctionCallExpression("fact", [new IntLiteral(5)])),
            ]),
            [fact]);

        evaluator.Evaluate(program);

        Assert.Equal([120], env.Outputs);
    }

    [Fact]
    public void MutualRecursion_EvenAndOdd()
    {
        FakeEnvironment env = new();
        AstEvaluator evaluator = new(env);

        FunctionDeclaration isEven = new(
            "isEven",
            BahchiType.Int,
            [new FunctionParameter("n", BahchiType.Int)],
            [
                new IfStatement(
                    Binary(BinaryOperator.Equal, new VariableExpression("n"), 0),
                    new ReturnStatement(new IntLiteral(1)),
                    null),
                new ReturnStatement(new FunctionCallExpression(
                    "isOdd",
                    [
                        Binary(BinaryOperator.Subtract, new VariableExpression("n"), 1),
                    ])),
            ]);

        FunctionDeclaration isOdd = new(
            "isOdd",
            BahchiType.Int,
            [new FunctionParameter("n", BahchiType.Int)],
            [
                new IfStatement(
                    Binary(BinaryOperator.Equal, new VariableExpression("n"), 0),
                    new ReturnStatement(new IntLiteral(0)),
                    null),
                new ReturnStatement(new FunctionCallExpression(
                    "isEven",
                    [
                        Binary(BinaryOperator.Subtract, new VariableExpression("n"), 1),
                    ])),
            ]);

        ProgramNode program = new(
            new MainFunction(
            [
                new PrintStatement(new FunctionCallExpression("isEven", [new IntLiteral(6)])),
                new PrintStatement(new FunctionCallExpression("isOdd", [new IntLiteral(6)])),
            ]),
            [isEven, isOdd]);

        evaluator.Evaluate(program);

        Assert.Equal([1, 0], env.Outputs);
    }

    private static BinaryExpression Binary(BinaryOperator op, int left, int right)
    {
        return Binary(op, new IntLiteral(left), new IntLiteral(right));
    }

    private static BinaryExpression Binary(BinaryOperator op, Expression left, Expression right)
    {
        return new BinaryExpression(left, op, right);
    }

    private static BinaryExpression Binary(BinaryOperator op, Expression left, int right)
    {
        return Binary(op, left, new IntLiteral(right));
    }

    private static ProgramNode ProgramWithStatement(Statement statement)
    {
        return new ProgramNode(new MainFunction([statement]));
    }
}