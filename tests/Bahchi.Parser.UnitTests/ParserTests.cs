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
            "void main() { print(Abs(-5)); }",
            "void main() { print(min()); }",
            "void main() { print(min(1)); }",
            "void main() { print(max(1, 2, 3)); }",
            "void main() { print(max(1 2)); }",
            "void main() { print(Max(1, 2)); }",
            "void main() { print(read(1)); }",
            "void main() { print(\"min\"(1, 2)); }",
            "void main() { print(\"max\"(1, 2)); }",
            "void main() { print(); }",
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

        PrintStatement print = Assert.IsType<PrintStatement>(
            Assert.Single(program.MainFunction.Body));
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

        PrintStatement print = Assert.IsType<PrintStatement>(
            Assert.Single(program.MainFunction.Body));
        BinaryExpression multiply = Assert.IsType<BinaryExpression>(print.Value);
        Assert.Equal(BinaryOperator.Multiply, multiply.Op);
        Assert.IsType<BinaryExpression>(multiply.Left);
    }

    [Fact]
    public void ParseProgramBuildsUnaryAst()
    {
        ProgramParser parser = new("void main() { print(--5); }");

        ProgramNode program = parser.ParseProgram();

        PrintStatement print = Assert.IsType<PrintStatement>(
            Assert.Single(program.MainFunction.Body));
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

        PrintStatement print = Assert.IsType<PrintStatement>(
            Assert.Single(program.MainFunction.Body));
        MinMaxExpression min = Assert.IsType<MinMaxExpression>(print.Value);
        Assert.True(min.IsMin);
        Assert.IsType<AbsExpression>(min.Left);
        MinMaxExpression max = Assert.IsType<MinMaxExpression>(min.Right);
        Assert.False(max.IsMin);
        Assert.Same(ReadExpression.Instance, max.Left);
    }
}