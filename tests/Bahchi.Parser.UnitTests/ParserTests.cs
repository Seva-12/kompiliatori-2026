using Bahchi.Ast;

using ProgramParser = Bahchi.Parser.Parser;

namespace Bahchi.Parser.UnitTests;

public class ParserTests
{
    public static TheoryData<string> InvalidPrograms()
    {
        return new TheoryData<string>
        {
            "void start() {}",
            "int main() {}",
            "void Main() {}",
            "void main( {}",
            "void main() }",
            "void main() {",
            "void main() {} 42",
            "",
            "void main() { 42 }",
            "void main() { 3.14; }",
            "void main() { -; }",
            "void main() { +; }",
            "void main() { (2 + 3; }",
            "void main() { (); }",
            "void main() { 2 + ; }",
            "void main() { print(abs()); }",
            "void main() { print(abs(1, 2)); }",
            "void main() { print(min()); }",
            "void main() { print(max(1 2)); }",
            "void main() { print(read(1)); }",
            "void main() { print(\"min\"(1, 2)); }",
            "void main() { print(\"max\"(1, 2)); }",
            "void main() { print(); }",
            "void main() { int = 5; }",
            "void main() { int x; }",
            "void main() { int x = ; }",
            "void main() { int x = 5 }",
            "void main() { int while = 5; }",
            "void main() { x = ; }",
            "void main() { x = 10 }",
            "void main() { int x = 5; print(2 + (x = 10)); }",
            "int foo(int) { return 5; } void main() {}",
            "int foo(int x,) { return x; } void main() {}",
            "int foo(int x int y) { return x; } void main() {}",
            "int foo() { return 5 } void main() {}",
            "void main() { foo(1,); }",
            "void main() { foo(1 2); }",
            "void main() { print(max()); }",
            "void main() { print(min(1,)); }",
        };
    }

    public static TheoryData<string> ValidPrograms()
    {
        return new TheoryData<string>
        {
            "void main() {}",
            "void main() {} // comment",
            "void main ( ) { }",
            "void main() { 42; }",
            "void main() { 42; 15; }",
            "void main() { -5; }",
            "void main() { +5; }",
            "void main() { --5; }",
            "void main() { print(10 / 0); }",
            "void main() { print(2147483647 + 1); }",
            "void main() { print(read()); }",
            "void main() { int x = 5; }",
            "void main() { int x = 2 + 3 * 4; }",
            "void main() { int x = read(); }",
            "void main() { int x = 5; int y = x + 3; }",
            "void main() { int x = 5; x = x + 1; }",
            "void main() { int x = 5; x + 2; }",
            "void main() { int x = 5; print(x); }",
            "void main() { int _value1 = 10; }",
            "void main() { int x = 5; int X = 10; }",
            "void main() { int abs = 5; print(abs); }",
            "void main() { int min = 5; print(min); }",
            "void main() { int max = 5; print(max); }",
            "int foo() { return 5; } void main() { print(foo()); }",
            "int add(int a, int b) { return a + b; } void main() { print(add(2, 3)); }",
            "void hello() { print(42); } void main() { hello(); }",
            "void show(int x) { print(x); } void main() { show(10); }",
            "void foo() { return; } void main() { foo(); }",
            "void main() { print(Abs(-5)); }",
            "void main() { print(Max(1, 2)); }",
            "void main() { print(min(1)); }",
            "void main() { print(max(1, 2, 3)); }",
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void ParseProgramAcceptsValidPrograms(string code)
    {
        ProgramParser parser = new(code);

        Exception? exception = Record.Exception(() => parser.ParseProgram());

        Assert.Null(exception);
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void ParseProgramRejectsInvalidPrograms(string code)
    {
        ProgramParser parser = new(code);

        Exception? exception = Record.Exception(() => parser.ParseProgram());

        Assert.IsType<FormatException>(exception);
    }

    [Fact]
    public void ParseProgramBuildsExpectedAstForPrint()
    {
        ProgramParser parser = new("void main() { print(2 + 3 * 4); }");

        ProgramNode program = parser.ParseProgram();

        PrintStatement print = Assert.IsType<PrintStatement>(Assert.Single(program.MainFunction.Body));
        BinaryExpression add = Assert.IsType<BinaryExpression>(print.Value);
        Assert.Equal(BinaryOperator.Add, add.Op);
        IntLiteral two = Assert.IsType<IntLiteral>(add.Left);
        Assert.Equal(2, two.Value);
        BinaryExpression multiply = Assert.IsType<BinaryExpression>(add.Right);
        Assert.Equal(BinaryOperator.Multiply, multiply.Op);
    }

    [Fact]
    public void ParseProgramBuildsParenthesizedAst()
    {
        ProgramParser parser = new("void main() { print((2 + 3) * 4); }");

        ProgramNode program = parser.ParseProgram();

        PrintStatement print = Assert.IsType<PrintStatement>(Assert.Single(program.MainFunction.Body));
        BinaryExpression multiply = Assert.IsType<BinaryExpression>(print.Value);
        Assert.Equal(BinaryOperator.Multiply, multiply.Op);
        Assert.IsType<BinaryExpression>(multiply.Left);
    }

    [Fact]
    public void ParseProgramBuildsUnaryAst()
    {
        ProgramParser parser = new("void main() { print(--5); }");

        ProgramNode program = parser.ParseProgram();

        PrintStatement print = Assert.IsType<PrintStatement>(Assert.Single(program.MainFunction.Body));
        UnaryExpression outer = Assert.IsType<UnaryExpression>(print.Value);
        Assert.Equal(UnaryOperator.Minus, outer.Op);
        UnaryExpression inner = Assert.IsType<UnaryExpression>(outer.Operand);
        Assert.Equal(UnaryOperator.Minus, inner.Op);
        IntLiteral literal = Assert.IsType<IntLiteral>(inner.Operand);
        Assert.Equal(5, literal.Value);
    }

    [Fact]
    public void ParseProgramBuildsReadAbsMinMaxAst()
    {
        ProgramParser parser = new(
            "void main() { print(min(abs(-1), max(read(), 2))); }");

        ProgramNode program = parser.ParseProgram();

        PrintStatement print = Assert.IsType<PrintStatement>(Assert.Single(program.MainFunction.Body));
        MinMaxExpression min = Assert.IsType<MinMaxExpression>(print.Value);
        Assert.True(min.IsMin);
        Assert.IsType<AbsExpression>(min.Arguments[0]);
        MinMaxExpression max = Assert.IsType<MinMaxExpression>(min.Arguments[1]);
        Assert.False(max.IsMin);
        Assert.Same(ReadExpression.Instance, max.Arguments[0]);
    }

    [Fact]
    public void ParseProgramBuildsVariableDeclarationAst()
    {
        ProgramParser parser = new("void main() { int x = 5; }");

        ProgramNode program = parser.ParseProgram();

        VariableDeclaration declaration = Assert.IsType<VariableDeclaration>(Assert.Single(program.MainFunction.Body));
        Assert.Equal("x", declaration.Name);
        IntLiteral literal = Assert.IsType<IntLiteral>(declaration.Initializer);
        Assert.Equal(5, literal.Value);
    }

    [Fact]
    public void ParseProgramBuildsVariableExpressionAst()
    {
        ProgramParser parser = new("void main() { print(x); }");

        ProgramNode program = parser.ParseProgram();

        PrintStatement print = Assert.IsType<PrintStatement>(Assert.Single(program.MainFunction.Body));
        VariableExpression variable = Assert.IsType<VariableExpression>(print.Value);
        Assert.Equal("x", variable.Name);
    }

    [Fact]
    public void ParseProgramBuildsAssignmentAst()
    {
        ProgramParser parser = new("void main() { x = 10; }");

        ProgramNode program = parser.ParseProgram();

        AssignmentStatement assignment = Assert.IsType<AssignmentStatement>(Assert.Single(program.MainFunction.Body));
        Assert.Equal("x", assignment.Name);
        IntLiteral literal = Assert.IsType<IntLiteral>(assignment.Value);
        Assert.Equal(10, literal.Value);
    }

    [Fact]
    public void ParseProgramBuildsFunctionDeclarationAndCallAst()
    {
        ProgramParser parser = new(
            "int add(int a, int b) { return a + b; } void main() { print(add(2, 3)); }");

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration function = Assert.Single(program.Functions);
        Assert.Equal("add", function.Name);
        Assert.True(function.ReturnsValue);
        Assert.Equal(["a", "b"], function.Parameters);

        ReturnStatement statement = Assert.IsType<ReturnStatement>(
            Assert.Single(function.Body));

        BinaryExpression add = Assert.IsType<BinaryExpression>(statement.Value);
        Assert.Equal(BinaryOperator.Add, add.Op);
        Assert.Equal("a", Assert.IsType<VariableExpression>(add.Left).Name);
        Assert.Equal("b", Assert.IsType<VariableExpression>(add.Right).Name);

        PrintStatement print = Assert.IsType<PrintStatement>(
            Assert.Single(program.MainFunction.Body));

        FunctionCallExpression call = Assert.IsType<FunctionCallExpression>(print.Value);
        Assert.Equal("add", call.Name);
        Assert.Equal(2, call.Arguments.Count);
        Assert.Equal(2, Assert.IsType<IntLiteral>(call.Arguments[0]).Value);
        Assert.Equal(3, Assert.IsType<IntLiteral>(call.Arguments[1]).Value);
    }
}