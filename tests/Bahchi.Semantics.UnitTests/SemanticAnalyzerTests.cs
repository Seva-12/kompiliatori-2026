using Bahchi.Ast;

namespace Bahchi.Semantics.UnitTests;

public class SemanticAnalyzerTests
{
    public static TheoryData<Statement> InvalidConditions()
    {
        return new TheoryData<Statement>
        {
            new IfStatement(new IntLiteral(1), new BlockStatement([]), null),
            new WhileStatement(new IntLiteral(1), new BlockStatement([])),
        };
    }

    [Fact]
    public void AnalyzeAssignsTypesToBinaryExpression()
    {
        IntLiteral left = new(2);
        IntLiteral right = new(3);
        BinaryExpression expression = new(left, BinaryOperator.Add, right);
        ProgramNode program = new(new MainFunction(
            [new PrintStatement(expression)]));

        SemanticAnalyzer.Analyze(program);

        Assert.Equal(BahchiType.Int, left.InferredType);
        Assert.Equal(BahchiType.Int, right.InferredType);
        Assert.Equal(BahchiType.Int, expression.InferredType);
    }

    [Fact]
    public void AnalyzeAssignsTypeToVariableExpression()
    {
        VariableExpression variable = new("x");
        ProgramNode program = new(new MainFunction(
        [
            new VariableDeclaration("x", new IntLiteral(5)),
            new PrintStatement(variable),
        ]));

        SemanticAnalyzer.Analyze(program);

        Assert.Equal(BahchiType.Int, variable.InferredType);
    }

    [Fact]
    public void AnalyzeAssignsVoidTypeToFunctionCall()
    {
        FunctionDeclaration function = new("f", BahchiType.Void, [], []);
        FunctionCallExpression call = new("f", []);
        ProgramNode program = new(
            new MainFunction([new ExpressionStatement(call)]),
            [function]);

        SemanticAnalyzer.Analyze(program);

        Assert.Equal(BahchiType.Void, call.InferredType);
    }

    [Fact]
    public void AnalyzeRejectsUndeclaredVariable()
    {
        ProgramNode program = new(new MainFunction(
            [new PrintStatement(new VariableExpression("x"))]));

        Assert.Throws<SemanticException>(
            () => SemanticAnalyzer.Analyze(program));
    }

    [Theory]
    [MemberData(nameof(InvalidConditions))]
    public void AnalyzeRejectsIntegerCondition(Statement statement)
    {
        ProgramNode program = new(new MainFunction([statement]));

        Assert.Throws<SemanticException>(() => SemanticAnalyzer.Analyze(program));
    }

    [Fact]
    public void AnalyzeRejectsBreakOutsideLoop()
    {
        ProgramNode program = new(new MainFunction([new BreakStatement()]));

        Assert.Throws<SemanticException>(() => SemanticAnalyzer.Analyze(program));
    }

    [Fact]
    public void AnalyzeAcceptsBreakInsideIfInsideWhile()
    {
        ProgramNode program = new(new MainFunction(
        [
            new WhileStatement(
                new BooleanLiteral(true),
                new IfStatement(
                    new BooleanLiteral(false),
                    new BreakStatement(),
                    null)),
        ]));

        Assert.Null(Record.Exception(() => SemanticAnalyzer.Analyze(program)));
    }

    [Fact]
    public void AnalyzeAcceptsFunctionReturningOnBothIfPaths()
    {
        FunctionDeclaration function = new(
            "f",
            BahchiType.Int,
            [],
            [
                new IfStatement(
                    new BooleanLiteral(true),
                    new ReturnStatement(new IntLiteral(1)),
                    new ReturnStatement(new IntLiteral(2))),
            ]);
        ProgramNode program = new(new MainFunction([]), [function]);

        Assert.Null(Record.Exception(() => SemanticAnalyzer.Analyze(program)));
    }

    [Fact]
    public void AnalyzeRejectsFunctionMissingReturnOnSomePath()
    {
        FunctionDeclaration function = new(
            "f",
            BahchiType.Int,
            [],
            [
                new IfStatement(
                    new BooleanLiteral(true),
                    new ReturnStatement(new IntLiteral(1)),
                    null),
            ]);
        ProgramNode program = new(new MainFunction([]), [function]);

        Assert.Throws<SemanticException>(() => SemanticAnalyzer.Analyze(program));
    }

    [Fact]
    public void AnalyzeAcceptsShadowingInNestedBlock()
    {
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

        Assert.Null(Record.Exception(() => SemanticAnalyzer.Analyze(program)));
    }

    [Fact]
    public void AnalyzeRejectsRedeclarationInSameBlock()
    {
        ProgramNode program = new(new MainFunction(
        [
            new VariableDeclaration("x", new IntLiteral(1)),
            new VariableDeclaration("x", new IntLiteral(2)),
        ]));

        Assert.Throws<SemanticException>(() => SemanticAnalyzer.Analyze(program));
    }
}