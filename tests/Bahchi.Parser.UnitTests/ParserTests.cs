using System.Globalization;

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
        };
    }

    public static TheoryData<string, string> PrintPrograms()
    {
        return new TheoryData<string, string>
        {
            { "void main() { print(42); }", "42" },
            { "void main() { print(+5); }", "5" },
            { "void main() { print(-5); }", "-5" },
            { "void main() { print(--5); }", "5" },
            { "void main() { print(---5); }", "-5" },
            { "void main() { print(6 * 7); }", "42" },
            { "void main() { print(10 / 3); }", "3" },
            { "void main() { print(10 % 3); }", "1" },
            { "void main() { print(-7 / 3); }", "-2" },
            { "void main() { print(-7 % 3); }", "-1" },
            { "void main() { print(24 / 3 * 2); }", "16" },
            { "void main() { print(2 + 3); }", "5" },
            { "void main() { print(10 - 3); }", "7" },
            { "void main() { print(20 - 5 - 3); }", "12" },
            { "void main() { print(2 + 3 * 4); }", "14" },
            { "void main() { print(20 - 8 / 2); }", "16" },
            { "void main() { print((2 + 3) * 4); }", "20" },
            { "void main() { print(2 * (3 + 4)); }", "14" },
            { "void main() { print(-(2 + 3)); }", "-5" },
            { "void main() { print(((2 + 3) * 4)); }", "20" },
            { "void main() { print(abs(-5)); }", "5" },
            { "void main() { print(abs(5)); }", "5" },
            { "void main() { print(abs(0)); }", "0" },
            { "void main() { print(abs(abs(2 - 5))); }", "3" },
            { "void main() { print(min(3, 7)); }", "3" },
            { "void main() { print(min(7, 3)); }", "3" },
            { "void main() { print(max(3, 7)); }", "7" },
            { "void main() { print(max(7, 3)); }", "7" },
            { "void main() { print(min(-3, -8)); }", "-8" },
            { "void main() { print(max(min(8, 3), abs(-5))); }", "5" },
        };
    }

    public static TheoryData<string, Type> RuntimeErrorPrograms()
    {
        return new TheoryData<string, Type>
        {
            { "void main() { print(10 / 0); }", typeof(DivideByZeroException) },
            { "void main() { print(10 % 0); }", typeof(DivideByZeroException) },
            { "void main() { print(2147483647 * 2); }", typeof(OverflowException) },
            { "void main() { print(2147483647 + 1); }", typeof(OverflowException) },
            { "void main() { print(-2147483647 - 2); }", typeof(OverflowException) },
            { "void main() { print(-(-2147483647 - 1)); }", typeof(OverflowException) },
            { "void main() { print((-2147483647 - 1) / -1); }", typeof(OverflowException) },
            { "void main() { print(abs(-2147483647 - 1)); }", typeof(OverflowException) },
        };
    }

    public static TheoryData<string, string, string> ReadPrograms()
    {
        return new TheoryData<string, string, string>
        {
            { "void main() { print(read()); }", "42", "42" },
            { "void main() { print(read()); }", "-15", "-15" },
            { "void main() { print(read()); }", "+7", "7" },
            { "void main() { print(read() - read()); }", "10\n3", "7" },
            { "void main() { print(read()); }", "-2147483648", "-2147483648" },
            { "void main() { print(max(read(), read() + 10)); }", "100\n1", "100" },
            { "void main() { print(read()); }", "0042", "42" },
            { "void main() { print(read()); }", " 42 ", "42" },
            { "void main() { print(read()); }", "\t\v42\f", "42" },
        };
    }

    public static TheoryData<string> InvalidInputs()
    {
        return new TheoryData<string>
        {
            "abc",
            "",
            "\n",
            "2147483648",
            "1.5",
            "42\0",
            "4 2",
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void ParseProgramAcceptsValidPrograms(string code)
    {
        ProgramParser parser = new(code, TextReader.Null, TextWriter.Null);

        Exception? exception = Record.Exception(parser.ParseProgram);

        Assert.Null(exception);
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void ParseProgramRejectsInvalidPrograms(string code)
    {
        ProgramParser parser = new(code, TextReader.Null, TextWriter.Null);

        Exception? exception = Record.Exception(parser.ParseProgram);

        Assert.IsType<FormatException>(exception);
    }

    [Theory]
    [MemberData(nameof(PrintPrograms))]
    public void ParseProgramPrintsInteger(string code, string expected)
    {
        using StringWriter writer = new();
        ProgramParser parser = new(code, TextReader.Null, writer);

        parser.ParseProgram();

        string result = writer.ToString();

        Assert.Equal(expected + Environment.NewLine, result);
    }

    [Theory]
    [MemberData(nameof(RuntimeErrorPrograms))]
    public void ParseProgramRejectsRuntimeErrors(string code, Type expectedType)
    {
        ProgramParser parser = new(code, TextReader.Null, TextWriter.Null);

        Exception? exception = Record.Exception(parser.ParseProgram);

        Assert.IsType(expectedType, exception);
    }

    [Theory]
    [MemberData(nameof(ReadPrograms))]
    public void ParseProgramReadsInteger(string code, string input, string expected)
    {
        using StringReader reader = new(input);
        using StringWriter writer = new();
        ProgramParser parser = new(code, reader, writer);

        parser.ParseProgram();

        string result = writer.ToString();

        Assert.Equal(expected + Environment.NewLine, result);
    }

    [Theory]
    [MemberData(nameof(InvalidInputs))]
    public void ParseProgramRejectsInvalidInput(string input)
    {
        string code = "void main() { print(read()); }";
        using StringReader reader = new(input);
        ProgramParser parser = new(code, reader, TextWriter.Null);

        Exception? exception = Record.Exception(parser.ParseProgram);

        Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public void ParseProgramPrintsIntegerRegardlessOfCulture()
    {
        NumberFormatInfo numberFormat = new()
        {
            NegativeSign = "\u2212",
        };
        using StringWriter writer = new(numberFormat);
        ProgramParser parser = new("void main() { print(-42); }", TextReader.Null, writer);
        parser.ParseProgram();
        Assert.Equal("-42" + Environment.NewLine, writer.ToString());
    }
}