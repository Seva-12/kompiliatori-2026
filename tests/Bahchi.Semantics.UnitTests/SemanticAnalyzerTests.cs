using Bahchi.Ast;

namespace Bahchi.Semantics.UnitTests;

public class SemanticAnalyzerTests
{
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
        FunctionDeclaration function = new("f", false, [], []);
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
}